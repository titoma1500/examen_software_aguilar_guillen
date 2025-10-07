namespace examen_software_aguilar_guillen;

// Implementación concreta de notificaciones por WhatsApp 
public class WhatsAppNotification_AG : INotification_AG
{
    // Envía una notificación por WhatsApp
    public void SendNotification_AG(string user, string message)
    {
        // Simulación de envío de mensaje por WhatsApp
        Console.WriteLine($"[WHATSAPP] Enviando mensaje de WhatsApp a {user}: {message}");
        Console.WriteLine($"[WHATSAPP] Mensaje de WhatsApp enviado exitosamente a {user}");
    }
}