using GestionEscolar.Model.Interfaces;
using GestionEscolar.Business.Interfaces;
using GestionEscolar.Business.Mappers;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;
using GestionEscolar.Model.Entities;
using GestionEscolar.Model.Enums;
using GestionEscolar.Model.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace GestionEscolar.Business.Services;

public class SolicitudService : ISolicitudService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IServiceBusService _serviceBusService;
    private readonly string _topicName;

    public SolicitudService(IUnitOfWork unitOfWork, IBlobStorageService blobStorageService, IServiceBusService serviceBusService, IConfiguration configutarion)
    {
        _unitOfWork = unitOfWork;
        _blobStorageService = blobStorageService;
        _serviceBusService = serviceBusService;
        _topicName = configutarion["AzureSettings:NombreTopicSolicitudes"] ?? "validate-files";
    }

    public async Task<Guid> CrearSolicitudCompleta(CrearSolicitudDto dto, List<int> listaBloques, string blobNameTemporal)
    {
        string urlArchivosFinal = await _blobStorageService.CommitChunkAsync(blobNameTemporal, listaBloques);

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            Solicitud solicitud = dto.MapToEntity();
            solicitud.Folio = GenerarFolio();
            solicitud.EstadoSolicitud = EnumEstadoSolicitud.Generada;

            await _unitOfWork.Solicitudes.AddAsync(solicitud);

            await _unitOfWork.SaveChangesAsync();

            Documento documento = new Documento()
            {
                Id = Guid.NewGuid(),
                IdSolicitud = solicitud.Id,
                NombreOriginal = dto.NombreArchivoOriginal,
                UrlArchivo = urlArchivosFinal,
                BlobName = blobNameTemporal,
                Peso = dto.PesoEnBytes,
                FechaCarga = DateTime.UtcNow,
                EstadoValidacion = EnumEstadoValidacion.Cargado
            };

            await _unitOfWork.Documentos.AddAsync(documento);
            await _unitOfWork.SaveChangesAsync();

            var evento = new
            {
                SolicitudId = solicitud.Id,
                Folio = solicitud.Folio,
                EmailAlumno = "atomico_5000@hotmail.com",
                Tipo = "NuevaSolicitud",
                Fecha = DateTime.UtcNow,
            };
            
            await _serviceBusService.PublicarMensajeAsync(evento, _topicName);
            
            await _unitOfWork.CommitTransactionAsync();
            
            return solicitud.Id;
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync();
            
            await _blobStorageService.EliminarArchivosAsync(blobNameTemporal);
            throw;
        }
    }

    public async Task<SolicitudDto?> ObtenerSolicitud(Guid id)
    {
        Solicitud? solicitud = await _unitOfWork.Solicitudes.GetByIdWhithIncludesAsync(
            id,
            "Alumno",
            "Servicio",
            "Documentos");
        
        if (solicitud == null) return null;
        return solicitud.MapToDto();
    }

    #region MetodosPrivados

    private string GenerarFolio()
    {
        return $"Sol-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
    }
    #endregion
}