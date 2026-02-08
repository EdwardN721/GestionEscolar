using GestionEscolar.Business.Services;
using GestionEscolar.Model.DTOs.Peticion;
using Microsoft.AspNetCore.Mvc;

namespace GestionEscolar.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DocumentosController : ControllerBase
{
    private readonly DocumentoService _documentoService;

    public DocumentosController(DocumentoService documentoService)
    {
        _documentoService = documentoService;
    }

    /// <summary>
    /// Permite a un administrativo Aprovar o rechazar un documento
    /// </summary>
    /// <param name="documento"></param>
    /// <returns></returns>
    [HttpPost("validar")]
    public async Task<IActionResult> ValidarDocumento([FromBody] ValidarDocumentoDto documento)
    {
        await _documentoService.ValidarDocumento(documento);
        return Ok(new { Mensaje = "Estado del documento actualizado correctamente" });
    }

    [HttpGet("descargar/{id:guid}")]
    public async Task<IActionResult> DescargarDocumento([FromRoute] Guid id)
    {
        string url = await _documentoService.ObtenerUrlDescarga(id);
        return Ok(new { Url = url });
    }
}