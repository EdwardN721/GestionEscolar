using GestionEscolar.Model.Enums;

namespace GestionEscolar.Model.DTOs.Respuesta;

public record DocumentoDto
{
    public Guid Id { get; init; }

    public string NombreOriginal { get; init; } = string.Empty;
    public string Extension { get; init; } = string.Empty;
    public long Peso { get; init; }
    public string UrlArchivo { get; init; } = string.Empty;
    
    public EnumEstadoValidacion EstadoValidacion { get; init; }
    public DateTime FechaCarga { get; init; }
};