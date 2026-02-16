using FluentValidation;
using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Business.Validators;

public class ActualizarContactoAlumnoValidator : AbstractValidator<ActualizarContactoAlumnoDto>
{
    public ActualizarContactoAlumnoValidator()
    {
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo no puede quedar vacío.")
                .EmailAddress().WithMessage("Correo inválido.");

            RuleFor(x => x.Telefono)
                .NotEmpty()
                .Matches(@"^\d{10}$").WithMessage("El teléfono debe ser de 10 dígitos.");
        }
    }
}