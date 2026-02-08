using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;

namespace GestionEscolar.Business.Interfaces;

public interface IAlumnosService
{
    public Task<AlumnoDto> RegistrarAlumno(CrearAlumnoDto request);
    public Task<IEnumerable<AlumnoDto>> ObtenerAlumnos();
    public Task<AlumnoDto> ObtenerAlumnoPorId(Guid id);
    public Task<AlumnoDto> ObtenerAlumnoPorMatricula(string matricula);
}