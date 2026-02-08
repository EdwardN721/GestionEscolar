using GestionEscolar.Business.Interfaces;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;
using Microsoft.AspNetCore.Mvc;

namespace GestionEscolar.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlumnoController : ControllerBase
{
    private readonly IAlumnosService _service;

    public AlumnoController(IAlumnosService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerAlumnos()
    {
        IEnumerable<AlumnoDto> alumnos = await _service.ObtenerAlumnos();
        return Ok(alumnos);
    }
    
    [HttpGet("id/{id:guid}")]
    public async Task<IActionResult> ObtenerAlumnoPorId([FromRoute] Guid id)
    {
        AlumnoDto alumno = await _service.ObtenerAlumnoPorId(id);
        return Ok(alumno);
    }
    
    [HttpGet("buscar/{matricula}")]
    public async Task<IActionResult> ObtenerAlumnos([FromRoute] string matricula)
    {
        AlumnoDto alumno = await _service.ObtenerAlumnoPorMatricula(matricula);
        return Ok(alumno);
    }

    [HttpPost]
    public async Task<IActionResult> RegistrarAlumno([FromBody] CrearAlumnoDto alumnoDto)
    {
        AlumnoDto alumno = await _service.RegistrarAlumno(alumnoDto);
        return CreatedAtAction(nameof(ObtenerAlumnos), new { id = alumno.Id }, alumnoDto);
    }
}