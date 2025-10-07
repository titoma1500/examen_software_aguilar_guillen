namespace examen_software_aguilar_guillen;

// Interfaz para canales de notificación 
public interface INotification_AG
{
    // Envía una notificación al usuario
    void SendNotification_AG(string user, string message);
}