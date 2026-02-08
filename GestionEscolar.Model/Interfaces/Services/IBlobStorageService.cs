namespace GestionEscolar.Model.Interfaces.Services;

public interface IBlobStorageService
{
    Task<string> SubirArchivoAsync(Stream archivo, string nombreArchivo);
    Task SubirChunkAsync(string nombreArchivo, Stream contenidoChunk, int numeroBloque);
    Task<string> CommitChunkAsync(string nombreBlob, IEnumerable<int> listaNumerosBloque);
    Task EliminarArchivosAsync(string nombreBlob);
    Task<string> ObtenerUrlDescargarAsync(string nombreBlob);
}