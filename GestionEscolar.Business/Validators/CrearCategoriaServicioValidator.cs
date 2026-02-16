using FluentValidation;
using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Business.Validators;

public class CrearCategoriaServicioValidator : AbstractValidator<CrearCategoriaServicioDto>
{
    public CrearCategoriaServicioValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del servicio es obligatorio.")
            .MaximumLength(50).WithMessage("Nombre demasiado largo.");

        RuleFor(x => x.Descripcion)
            .MaximumLength(100).WithMessage("La descripción es muy larga.");
    }
}