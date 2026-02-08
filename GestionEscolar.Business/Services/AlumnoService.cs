using GestionEscolar.Business.Interfaces;
using GestionEscolar.Business.Mappers;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;
using GestionEscolar.Model.Entities;
using GestionEscolar.Model.Exceptions;
using GestionEscolar.Model.Interfaces;

namespace GestionEscolar.Business.Services;

public class AlumnoService : IAlumnosService
{
    private readonly IUnitOfWork _unitOfWork;

    public AlumnoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AlumnoDto> RegistrarAlumno(CrearAlumnoDto request)
    {
        IEnumerable<Alumno> existe = await _unitOfWork.Alumnos.FindAsync(a => a.Matricula == request.Matricula);
        if (existe.Any())
        {
            throw new NotFoundException($"Alumno con matricula {request.Matricula} ya existe");
        }
        
        Alumno nuevoAlumno = request.MapToEntity();
        
        await _unitOfWork.Alumnos.AddAsync(nuevoAlumno);
        await _unitOfWork.SaveChangesAsync();
        
        return nuevoAlumno.MapToDto();
    }

    public async Task<IEnumerable<AlumnoDto>> ObtenerAlumnos()
    {
        IEnumerable<Alumno> alumnos = await _unitOfWork.Alumnos.GetAllAsync();
        return alumnos.MapToDto();
    }

    public async Task<AlumnoDto> ObtenerAlumnoPorId(Guid id)
    {
        Alumno? alumno = await _unitOfWork.Alumnos.GetByIdAsync(id);
        
        if (alumno == null)
        {
            throw new NotFoundException($"Alumno no encontrado {id}");
        }
        
        return alumno.MapToDto();
    }

    public async Task<AlumnoDto> ObtenerAlumnoPorMatricula(string matricula)
    {
        Alumno? alumno = await _unitOfWork.Alumnos.GetByAsync(a => a.Matricula == matricula);
        if (alumno == null)
        {
            throw new NotFoundException($"Alumno no encontrado {matricula}");
        }
        return alumno.MapToDto();
    }
}