namespace GestionEscolar.Model.DTOs.Peticion;

public record AnexarDocumentoDto
{
    public Guid IdSolicitud { get; init; }
    public string NombreOriginal { get; init; } = string.Empty;
    public string Extension { get; init; } = string.Empty;

    public string BlobName { get; init; } = string.Empty;
    public long Peso { get; init; }
};