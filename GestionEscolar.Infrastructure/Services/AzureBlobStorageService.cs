using System.Text;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using GestionEscolar.Model.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace GestionEscolar.Infrastructure.Services;

public class AzureBlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;

    public AzureBlobStorageService(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AzureStorage");
        _containerName = configuration["AzureSetting:ContainerName"] ?? "zona-bronce";
        
        _blobServiceClient = new BlobServiceClient(connectionString);
    }

    public async Task<string> SubirArchivoAsync(Stream archivo, string nombreArchivo)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
        
        var blobClient = containerClient.GetBlobClient(nombreArchivo);
        
        await blobClient.UploadAsync(archivo, overwrite: true);
        
        return blobClient.Uri.ToString();
    }

    public async Task SubirChunkAsync(string nombreArchivo, Stream contenidoChunk, int numeroBloque)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        await containerClient.CreateIfNotExistsAsync();
        
        var blobClient = containerClient.GetBlockBlobClient(nombreArchivo);
        
        string blockIdBase64 = GenerarBlockId(numeroBloque);
        
        await blobClient.StageBlockAsync(blockIdBase64, contenidoChunk);
    }

    public async Task<string> CommitChunkAsync(string nombreBlob, IEnumerable<int> listaNumerosBloque)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlockBlobClient(nombreBlob);

        var blockIdsBase64 = listaNumerosBloque.Select(id => GenerarBlockId(id));

        await blobClient.CommitBlockListAsync(blockIdsBase64);
        return blobClient.Uri.ToString();
    }

    public async Task EliminarArchivosAsync(string nombreBlob)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlobClient(nombreBlob);
        await blobClient.DeleteIfExistsAsync();
    }

    public async Task<string> ObtenerUrlDescargarAsync(string nombreBlob)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlobClient(nombreBlob);
        return blobClient.Uri.ToString();
    }

    #region MetodosPrivados

    private string GenerarBlockId(int numeroBloque)
    {
     string idString = numeroBloque.ToString("000000");
     byte[] bytes = Encoding.UTF8.GetBytes(idString);
     return Convert.ToBase64String(bytes);
    }
    #endregion
}