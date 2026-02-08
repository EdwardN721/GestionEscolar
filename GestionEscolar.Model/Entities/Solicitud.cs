using GestionEscolar.Model.Enums;

namespace GestionEscolar.Model.Entities;

public class Solicitud : BaseEntity
{
    public Guid IdAlumno { get; set; }
    public Guid IdServicio { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime FechaSolicitud { get; set; }  = DateTime.UtcNow;
    public EnumEstadoSolicitud EstadoSolicitud { get; set; }

    public virtual Alumno? Alumno { get; set; }
    public virtual CategoriaServicio? Servicio { get; set; }
    
    public virtual ICollection<Documento> Documentos { get; set; } = new List<Documento>();
}