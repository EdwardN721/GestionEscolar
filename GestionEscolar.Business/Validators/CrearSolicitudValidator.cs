using FluentValidation;
using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Business.Validators;

public class CrearSolicitudValidator : AbstractValidator<CrearSolicitudDto>
{
    public CrearSolicitudValidator()
    {
        RuleFor(x => x.IdAlumno)
            .NotEmpty().WithMessage("El alumno es requerido.");

        RuleFor(x => x.IdServicio)
            .NotEmpty().WithMessage("El servicio es requerido.");

        // Validaciones del Archivo
        RuleFor(x => x.BlobName)
            .NotEmpty().WithMessage("Falta el identificador del archivo (BlobName).");

        RuleFor(x => x.NombreOriginal)
            .NotEmpty().WithMessage("El nombre original del archivo es requerido.");

        RuleFor(x => x.PesoTotal)
            .GreaterThan(0).WithMessage("El archivo no puede estar vacío (0 bytes).");

        // Validamos que haya al menos 1 bloque subido
        RuleFor(x => x.ListaBloques)
            .NotEmpty().WithMessage("No se han subido fragmentos del archivo.")
            .Must(x => x.Count > 0).WithMessage("La lista de bloques está vacía.");
    }
}