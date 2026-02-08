using GestionEscolar.Model.Entities;
using GestionEscolar.Business.Mappers;
using GestionEscolar.Model.Interfaces;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Business.Interfaces;
using GestionEscolar.Model.DTOs.Respuesta;

namespace GestionEscolar.Business.Services;

public class CatalogoServicioService : ICatalogoService
{
    private readonly IUnitOfWork _unitOfWork;

    public CatalogoServicioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoriaServicioDto> CrearServicio(CrearCategoriaServicioDto categoriaDto)
    {
        CategoriaServicio nuevaCategoria = categoriaDto.MapToEntity();
        
        await _unitOfWork.CategoriasServicios.AddAsync(nuevaCategoria);
        await _unitOfWork.SaveChangesAsync();
        
        return nuevaCategoria.MapToDto();
    }

    public async Task<IEnumerable<CategoriaServicioDto>> ObtenerServiciosActivos()
    {
        IEnumerable<CategoriaServicio> servicios = await _unitOfWork.CategoriasServicios.FindAsync(s => s.Activo);
        
        return servicios.MapToDto();
    }

    public async Task<IEnumerable<CategoriaServicioDto>> ObtenerTodosServicios()
    {
        IEnumerable<CategoriaServicio> servicios = await _unitOfWork.CategoriasServicios.GetAllAsync();

        return servicios.MapToDto();
    }
}