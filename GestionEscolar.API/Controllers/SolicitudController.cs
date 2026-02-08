using Azure.Storage.Blobs;
using GestionEscolar.Business.Interfaces;
using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.Entities;
using GestionEscolar.Model.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionEscolar.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SolicitudController : ControllerBase
{
    private readonly IBlobStorageService _blobService;
    private readonly ISolicitudService _solicitudService;

    public SolicitudController(IBlobStorageService blobService, ISolicitudService solicitudService)
    {
        _blobService = blobService ?? throw new ArgumentNullException(nameof(blobService));
        _solicitudService = solicitudService ?? throw new ArgumentNullException(nameof(solicitudService));
    }

    /// <summary>
    /// Recibe un pedazo del archivo (Chunk) y lo sube a una zona temporal en Azure.
    /// </summary>
    [HttpPost("upload-chunk")]
    public async Task<IActionResult> UploadChunk(IFormFile file, [FromQuery] string blobName, [FromQuery] int index)
    {
        using var stream = file.OpenReadStream();
        await _blobService.SubirChunkAsync(blobName, stream, index);
        return Ok();
    }

    /// <summary>
    /// Finaliza la carga del archivo y crea la solicitud en Base de Datos.
    /// Inicia la Transacción Distribuida (Blob + SQL + ServiceBus).
    /// </summary>
    [HttpPost("crear")]
    public async Task<IActionResult> CrearSolicitud([FromBody] CrearSolicitudRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        CrearSolicitudDto dto = new CrearSolicitudDto() 
        { 
            IdAlumno = request.IdAlumno,
            IdServicio = request.IdServicio,
            NombreArchivoOriginal = request.NombreOriginal,
            PesoEnBytes = request.PesoTotal, 
        };
        
        var idSolicitud = await _solicitudService.CrearSolicitudCompleta(
            dto,
            request.ListaBloques,
            request.BlobName);
        
        return Ok(new 
        {
            Mensaje = $"Solicitud {idSolicitud} creada correctamente.",
            IdSolicitud = idSolicitud 
        });
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(Guid id)
    {
        var solicitud = await _solicitudService.ObtenerSolicitud(id);
        if (solicitud == null) return NotFound();
        return Ok(solicitud);
    }
    
    public class CrearSolicitudRequest
    {
        public Guid IdAlumno { get; set; }
        public Guid IdServicio { get; set; }
        public string BlobName { get; set; }      // El nombre temporal (GUID)
        public string NombreOriginal { get; set; } // "Constancia.pdf"
        public long PesoTotal { get; set; }
        public List<int> ListaBloques { get; set; } // [1, 2, 3...]
    }
}
