namespace AdapterPattern.Interfaces
{
    // Interfaz que define el contrato para enviar mensajes, que es lo que nuestra aplicación espera
    public interface IMessageSender
    {
        void Send(string message);
    }
}
