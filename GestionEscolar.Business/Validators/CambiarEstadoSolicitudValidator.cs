using FluentValidation;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.Enums;

namespace GestionEscolar.Business.Validators;

public class CambiarEstadoSolicitudValidator : AbstractValidator<CambiarEstadoSolicitudDto>
{
    public CambiarEstadoSolicitudValidator()
    {
        RuleFor(x => x.IdSolicitud).NotEmpty();
        
        // Validar que el int enviado corresponda a un valor real del Enum
        RuleFor(x => x.NuevoEstado)
            .IsInEnum().WithMessage("Estado de solicitud inválido.");

        // Lógica condicional: Si el estado es 'Rechazado' (2), comentarios son obligatorios
        RuleFor(x => x.Observaciones)
            .NotEmpty()
            .When(x => x.NuevoEstado == EnumEstadoSolicitud.Rechazado)
            .WithMessage("Es obligatorio agregar un comentario al rechazar una solicitud.");
    }
}