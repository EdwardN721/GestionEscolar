using GestionEscolar.Model.DTOs.Peticion;

namespace GestionEscolar.Business.Interfaces;

public interface IDocumentoService
{
    Task ValidarDocumento(ValidarDocumentoDto dto);
    Task<string> ObtenerUrlDescarga(Guid idDocumento);
}