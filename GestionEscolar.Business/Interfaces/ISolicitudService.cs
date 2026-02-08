using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;

namespace GestionEscolar.Business.Interfaces;

public interface ISolicitudService
{
    Task<Guid> CrearSolicitudCompleta(CrearSolicitudDto dto, List<int> listaBloques, string blobNameTemporal);
    Task<SolicitudDto?> ObtenerSolicitud(Guid id);
}