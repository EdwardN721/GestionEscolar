using GestionEscolar.Model.Enums;

namespace GestionEscolar.Model.DTOs.Peticion;

public record ValidarDocumentoDto
{
    public Guid IdDocumento { get; init; }
    public EnumEstadoValidacion Estado { get; init; }
    public string Observaciones { get; init; } = string.Empty;
};