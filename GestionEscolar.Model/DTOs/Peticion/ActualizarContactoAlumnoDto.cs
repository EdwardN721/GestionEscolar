namespace GestionEscolar.Model.DTOs.Peticion;

public record ActualizarContactoAlumnoDto
{
    public string Email { get; init; } = string.Empty;
    public string Telefono { get; init; } = string.Empty;
};