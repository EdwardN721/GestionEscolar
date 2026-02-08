using GestionEscolar.Business.Interfaces;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;
using Microsoft.AspNetCore.Mvc;

namespace GestionEscolar.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogoServicioController : ControllerBase
{
    private readonly ICatalogoService _service;

    public CatalogoServicioController(ICatalogoService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }
    
    /// <summary>
    /// Obtener todos los servicios
    /// </summary>
    /// <returns>Lista de servicios</returns>
    [HttpGet]
    public async Task<IActionResult> ObtenerServicios()
    {
        IEnumerable<CategoriaServicioDto> servicios = await _service.ObtenerTodosServicios();
        return Ok(servicios);
    }
    
    /// <summary>
    /// Obtener todos los servicios activos
    /// </summary>
    /// <returns>Lista de servicios activos</returns>
    [HttpGet("activos")]
    public async Task<IActionResult> ObtenerServiciosActivos()
    {
        IEnumerable<CategoriaServicioDto> servicios = await _service.ObtenerServiciosActivos();
        return Ok(servicios);
    }
    
    /// <summary>
    /// Crear un nuevo tipo de servicio/trámite
    /// </summary>
    /// <param name="categoriaServicioDto">Dto para crear servicio</param>
    /// <returns>Servicio creado</returns>
    [HttpPost]
    public async Task<IActionResult> CrearServicio([FromBody] CrearCategoriaServicioDto categoriaServicioDto)
    {
        CategoriaServicioDto servicio = await _service.CrearServicio(categoriaServicioDto);
        return Ok(servicio);
    }
}