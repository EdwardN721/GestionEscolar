using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestionEscolar.API.Filters;

public class AsyncValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // 1. Recorremos todos los argumentos que llegan al endpoint (ej: CrearAlumnoDto)
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument == null) continue;

            // 2. Usamos reflexión para obtener el tipo del argumento
            Type argumentType = argument.GetType();

            // 3. Buscamos si existe un IValidator<TipoDelArgumento> en los servicios
            Type validatorType = typeof(IValidator<>).MakeGenericType(argumentType);

            // Intentamos obtener el servicio (Validador)
            if (context.HttpContext.RequestServices.GetService(validatorType) is IValidator validator)
            {
                // 4. Ejecutamos la validación ASÍNCRONA
                // FluentValidation requiere un ValidationContext
                var validationContext = new ValidationContext<object>(argument);
                var validationResult = await validator.ValidateAsync(validationContext);

                // 5. Si hay errores, cortamos el flujo aquí
                if (!validationResult.IsValid)
                {
                    // Convertimos el error al formato estándar de ASP.NET
                    context.Result =
                        new BadRequestObjectResult(new ValidationProblemDetails(validationResult.ToDictionary()));
                    return; // IMPORTANTE: El 'next' no se llama, el controlador nunca se ejecuta                }
                }
            }
        }

        // 6. Si todo está bien (o no había validadores), continuamos al Controlador
        await next();
    }
}