using FluentValidation;
using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Business.Validators;

public class AnexarDocumentoValidator : AbstractValidator<AnexarDocumentoDto>
{
    public AnexarDocumentoValidator()
    {
        RuleFor(x => x.IdSolicitud).NotEmpty();
        RuleFor(x => x.BlobName).NotEmpty()
            .NotEmpty().WithMessage("Falta el identificador del archivo.");
        RuleFor(x => x.NombreOriginal).NotEmpty();
        RuleFor(x => x.Extension).NotEmpty()
            .WithMessage("Falta la extensión del archivo.");
        RuleFor(x => x.Peso).GreaterThan(0)
            .WithMessage("El peso del archivo es cero.");
    }
}