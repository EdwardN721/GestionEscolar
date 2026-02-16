using FluentValidation;
using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Business.Validators;

public class CrearAlumnoValidator : AbstractValidator<CrearAlumnoDto>
{
    public CrearAlumnoValidator()
    {
        RuleFor(a => a.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede exceder de 100 caracteres.");

        RuleFor(a => a.PrimerApellido)
            .NotEmpty().WithMessage("El primer apellido es obligatorio.");

        RuleFor(a => a.Matricula)
            .NotEmpty().WithMessage("La matricula es obligatoria.")
            .Length(8, 8).WithMessage("La matricula debe tener 8 caracteres.");
        
        RuleFor(a => a.Email)
            .NotEmpty().WithMessage("El email es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo es inválido.");

        RuleFor(a => a.Telefono)
            .Matches(@"^\d+$").WithMessage("El teléfono solo debe contener números.")
            .When(a => !string.IsNullOrEmpty(a.Telefono));
    }
}