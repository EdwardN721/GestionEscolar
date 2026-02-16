namespace GestionEscolar.Model.DTOs.Peticion;

public record CrearSolicitudDto
{
    public Guid IdAlumno { get; init; }
    public Guid IdServicio { get; init; }
    
    public string NombreOriginal { get; init; } = string.Empty;
    public long PesoTotal {get; init;}

    public string BlobName { get; init; } = string.Empty;
    public List<int> ListaBloques { get; init; } = new();
};