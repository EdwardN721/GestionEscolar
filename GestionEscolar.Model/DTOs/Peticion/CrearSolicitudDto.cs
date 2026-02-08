namespace GestionEscolar.Model.DTOs.Peticion;

public record CrearSolicitudDto
{
    public Guid IdAlumno { get; init; }
    public Guid IdServicio { get; init; }
    
    public string NombreArchivoOriginal { get; init; } = string.Empty;
    public long PesoEnBytes {get; init;}
};