namespace GestionEscolar.Model.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public bool Eliminado { get; set; }
}