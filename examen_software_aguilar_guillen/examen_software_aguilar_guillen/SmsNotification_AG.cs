namespace examen_software_aguilar_guillen;

// Implementación concreta de notificaciones por SMS (Principio de Responsabilidad Única)
public class SmsNotification_AG : INotification_AG
{
    // Envía notificación por SMS
    public void SendNotification_AG(string user, string message)
    {
        // Simulación de envío de SMS
        Console.WriteLine($"[SMS] Enviando SMS a {user}: {message}");
        Console.WriteLine($"[SMS] Mensaje de texto enviado exitosamente al número de {user}");
    }
}