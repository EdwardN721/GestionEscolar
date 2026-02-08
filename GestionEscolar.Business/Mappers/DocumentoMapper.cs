using GestionEscolar.Model.DTOs.Respuesta;
using GestionEscolar.Model.Entities;

namespace GestionEscolar.Business.Mappers;

public static class DocumentoMapper
{
    public static DocumentoDto MapToDto(this Documento entity)
    {
        return new DocumentoDto
        {
            Id = entity.Id,
            NombreOriginal = entity.NombreOriginal,
            Extension = Path.GetExtension(entity.NombreOriginal),
            Peso = entity.Peso,
            EstadoValidacion = entity.EstadoValidacion,
            UrlArchivo = entity.UrlArchivo,
            FechaCarga = entity.FechaCarga
        };
    }

    public static IEnumerable<DocumentoDto> MapToDto(this IEnumerable<Documento>? entities)
    {
        if (entities == null) return Enumerable.Empty<DocumentoDto>();
        
        return entities.Select(MapToDto);
    }
}