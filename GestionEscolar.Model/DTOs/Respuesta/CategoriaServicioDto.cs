using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Model.DTOs.Respuesta;

public record CategoriaServicioDto : CrearCategoriaServicioDto
{
    public Guid Id { get; init; }
};