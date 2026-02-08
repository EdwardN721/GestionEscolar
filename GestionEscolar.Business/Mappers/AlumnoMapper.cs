using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;
using GestionEscolar.Model.Entities;

namespace GestionEscolar.Business.Mappers;

public static class AlumnoMapper
{
    public static Alumno MapToEntity(this CrearAlumnoDto alumno)
    {
        return new Alumno
        {
            Matricula = alumno.Matricula,
            Nombre = alumno.Nombre,
            ApellidoPaterno = alumno.PrimerApellido,
            ApellidoMaterno = alumno.SegundoApellido,
            Telefono = alumno.Telefono,
            Email = alumno.Email,
        };
    }

    public static AlumnoDto MapToDto(this Alumno alumno)
    {
        return new AlumnoDto
        {
            Id =  alumno.Id,
            Matricula = alumno.Matricula,
            Nombre = alumno.Nombre,
            PrimerApellido = alumno.ApellidoPaterno,
            SegundoApellido = alumno.ApellidoMaterno,
            Telefono = alumno.Telefono,
            Email = alumno.Email,
            FechaRegistro = alumno.FechaRegistro
        };
    }

    public static IEnumerable<AlumnoDto> MapToDto(this IEnumerable<Alumno>? alumno)
    {
        if (alumno == null) return Enumerable.Empty<AlumnoDto>();
        
        return alumno.Select(MapToDto);
    }
}