using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;
using GestionEscolar.Model.Entities;

namespace GestionEscolar.Business.Mappers;

public static class SolicitudMapper
{
    public static Solicitud MapToEntity(this CrearSolicitudDto entity)
    {
        return new Solicitud
        {
            IdAlumno = entity.IdAlumno,
            IdServicio = entity.IdServicio
        };
    }

    public static SolicitudDto MapToDto(this Solicitud entity)
    {
        return new SolicitudDto
        {
            Id = entity.Id,
            Folio = entity.Folio,
            FechaSolicitud = entity.FechaSolicitud,
            Estado = entity.EstadoSolicitud,
            IdAlumno = entity.IdAlumno,
            Nombre = entity.Alumno != null 
                ? $"{entity.Alumno.Nombre} {entity.Alumno.ApellidoPaterno}"
                : "Desconocido",
            MatriculaAlumno = entity.Alumno?.Matricula ?? "S/M",
            IdServicio = entity.IdServicio,
            NombreServicio = entity.Servicio?.Nombre
                ?? "Servicio no encontrado.",
            
            Documentos = entity.Documentos.MapToDto()
        };
    }

    public static IEnumerable<SolicitudDto> MapToDto(this IEnumerable<Solicitud>? entities)
    {
        if (entities == null) return Enumerable.Empty<SolicitudDto>();
        return entities.Select(MapToDto);
    }
}