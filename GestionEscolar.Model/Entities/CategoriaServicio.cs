namespace GestionEscolar.Model.Entities;

public class CategoriaServicio : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; }
}