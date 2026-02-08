namespace GestionEscolar.Model.DTOs.Peticion;

public record CrearAlumnoDto
{
    public string Matricula { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string PrimerApellido { get; init; } = string.Empty;
    public string SegundoApellido { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Telefono { get; init; } = string.Empty;
};