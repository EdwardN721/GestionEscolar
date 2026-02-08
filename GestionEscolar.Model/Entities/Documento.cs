using GestionEscolar.Model.Enums;

namespace GestionEscolar.Model.Entities;

public class Documento : BaseEntity
{
    public Guid IdSolicitud { get; set; }
    public string NombreOriginal { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public long Peso { get; set; }
    
    public string UrlArchivo { get; set; } = string.Empty;
    public string BlobName { get; set; } = string.Empty;
    
    public EnumEstadoValidacion EstadoValidacion { get; set; }
    public DateTime FechaCarga { get; set; } = DateTime.UtcNow;
    
    public virtual Solicitud? Solicitud { get; set; }
}