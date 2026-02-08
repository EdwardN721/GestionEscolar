namespace GestionEscolar.Model.Interfaces.Services;

public interface IServiceBusService
{
    Task PublicarMensajeAsync<T>(T mensaje, string nombreTopic);
}