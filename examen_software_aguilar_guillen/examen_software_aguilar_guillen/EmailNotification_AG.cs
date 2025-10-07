namespace examen_software_aguilar_guillen;

// Implementación concreta de notificaciones por correo electrónico (Principio de Responsabilidad Única)
public class EmailNotification_AG : INotification_AG
{
    // Envía notificación por correo electrónico
    public void SendNotification_AG(string user, string message)
    {
        // Simulación de envío de correo electrónico
        Console.WriteLine($"[EMAIL] Enviando correo a {user}: {message}");
        Console.WriteLine($"[EMAIL] Correo electrónico enviado exitosamente a {user}");
    }
}