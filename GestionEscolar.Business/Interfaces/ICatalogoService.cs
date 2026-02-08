using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;

namespace GestionEscolar.Business.Interfaces;

public interface ICatalogoService
{
    public Task<CategoriaServicioDto> CrearServicio(CrearCategoriaServicioDto categoriaDto);
    public Task<IEnumerable<CategoriaServicioDto>> ObtenerServiciosActivos();
    public Task<IEnumerable<CategoriaServicioDto>> ObtenerTodosServicios();
}