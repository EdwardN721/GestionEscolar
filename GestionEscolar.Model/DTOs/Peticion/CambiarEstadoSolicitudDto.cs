using GestionEscolar.Model.Enums;

namespace GestionEscolar.Model.DTOs.Peticion;

public record CambiarEstadoSolicitudDto
{
    public Guid IdSolicitud { get; init; }
    public EnumEstadoSolicitud NuevoEstado { get; init; }
    public string Observaciones { get; init; } = string.Empty;
};