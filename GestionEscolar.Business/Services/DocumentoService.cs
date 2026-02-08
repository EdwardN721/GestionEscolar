using GestionEscolar.Business.Interfaces;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.Entities;
using GestionEscolar.Model.Exceptions;
using GestionEscolar.Model.Interfaces;
using GestionEscolar.Model.Interfaces.Services;

namespace GestionEscolar.Business.Services;

public class DocumentoService : IDocumentoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBlobStorageService _blobService;

    public DocumentoService(IUnitOfWork unitOfWork, IBlobStorageService blobService)
    {
        _unitOfWork = unitOfWork;
        _blobService = blobService;
    }

    public async Task ValidarDocumento(ValidarDocumentoDto dto)
    {
        Documento? documento = await _unitOfWork.Documentos.GetByIdAsync(dto.IdDocumento);
        if (documento == null) throw new NotFoundException("Documento no encontrado");

        documento.EstadoValidacion = dto.NuevoEstado;
        
        _unitOfWork.Documentos.UpdateAsync(documento);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<string> ObtenerUrlDescarga(Guid idDocumento)
    {
        Documento? documento = await _unitOfWork.Documentos.GetByIdAsync(idDocumento);
        if (documento == null) throw new NotFoundException("Documento no encontrado");

        return await _blobService.ObtenerUrlDescargarAsync(documento.BlobName);
    }
}