using System.Text.Json;
using Azure.Messaging.ServiceBus;
using GestionEscolar.Model.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace GestionEscolar.Infrastructure.Services;

public class AzureServiceBusService : IServiceBusService, IAsyncDisposable 
{
    private readonly ServiceBusClient _serviceBusClient;

    public AzureServiceBusService(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AzureServiceBus");

        _serviceBusClient = new ServiceBusClient(connectionString);
    }

    public async Task PublicarMensajeAsync<T>(T mensaje, string nombreTopic)
    {
        await using var sender = _serviceBusClient.CreateSender(nombreTopic);
        
        string jsonBody = JsonSerializer.Serialize(mensaje);
        var busMessage = new ServiceBusMessage(jsonBody)
        {
            MessageId = Guid.NewGuid().ToString(),
            Subject = typeof(T).Name
        };
        
        await sender.SendMessageAsync(busMessage);
    }

    public async ValueTask DisposeAsync()
    {
        if (_serviceBusClient != null)
        {
            await _serviceBusClient.DisposeAsync();
        }
    }
}