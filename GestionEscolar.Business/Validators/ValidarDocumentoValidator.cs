using FluentValidation;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.Enums;

namespace GestionEscolar.Business.Validators;

public class ValidarDocumentoValidator : AbstractValidator<ValidarDocumentoDto>
{
    public ValidarDocumentoValidator()
    {
        RuleFor(x => x.IdDocumento)
            .NotEmpty();

        RuleFor(x => x.Estado)
            .IsInEnum().WithMessage("Estado de validación inválido.");

        // Si el documento es 'Invalido' o 'Rechazado', exigir observaciones
        RuleFor(x => x.Observaciones)
            .NotEmpty()
            .When(x => x.Estado == EnumEstadoValidacion.Invalido || x.Estado == EnumEstadoValidacion.Rechazado)
            .WithMessage("Debes indicar por qué el documento no es válido.");
    }
}