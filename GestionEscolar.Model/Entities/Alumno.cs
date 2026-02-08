namespace GestionEscolar.Model.Entities;

public class Alumno : BaseEntity
{
    public string Matricula { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }  = DateTime.UtcNow;

    public virtual ICollection<Solicitud> Solicitudes { get; set; } = new List<Solicitud>();}