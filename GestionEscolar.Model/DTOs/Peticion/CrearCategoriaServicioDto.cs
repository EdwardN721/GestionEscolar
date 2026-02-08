namespace GestionEscolar.Model.DTOs.Peticion;

public record CrearCategoriaServicioDto
{
    public string Nombre { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public bool Activo { get; init; } 
};