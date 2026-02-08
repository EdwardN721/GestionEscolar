using GestionEscolar.Model.Enums;

namespace GestionEscolar.Model.DTOs.Respuesta;

public record SolicitudDto
{
    public Guid Id { get; init; }
    public string Folio { get; init; } = string.Empty;
    public DateTime FechaSolicitud { get; init; }
    public EnumEstadoSolicitud Estado { get; init; }
    
    public Guid IdAlumno { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string ApellidoPaterno { get; init; } = string.Empty;
    public string ApellidoMaterno { get; init; } = string.Empty;
    public string MatriculaAlumno { get; init; } = string.Empty;
        
    public Guid IdServicio { get; init; }
    public string NombreServicio { get; init; } = string.Empty;

    // Lista de documentos asociados (Respuesta anidada)
    public IEnumerable<DocumentoDto> Documentos { get; init; } = new List<DocumentoDto>();
};