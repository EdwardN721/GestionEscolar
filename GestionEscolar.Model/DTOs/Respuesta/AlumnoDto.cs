using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Model.DTOs.Respuesta;

public record AlumnoDto : CrearAlumnoDto
{ 
    public Guid Id { get; init; } 
    public DateTime FechaRegistro { get; init; }
};