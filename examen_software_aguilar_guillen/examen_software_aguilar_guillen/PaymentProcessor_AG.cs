namespace examen_software_aguilar_guillen;

// Procesador principal de los pagos
public class PaymentProcessor_AG
{
    //Se implementa la inyección de dependencias con las interfaces de métodos de pago y notificaciones
    private readonly IMethod_AG paymentMethod;
    private readonly INotification_AG notificationChannel;

    //Inyección de dependencias por constructor
    public PaymentProcessor_AG(IMethod_AG paymentMethod, INotification_AG notificationChannel)
    {
        this.paymentMethod = paymentMethod;
        this.notificationChannel = notificationChannel;
    }

    // Procesa el pago y envía la notificación
    public void ProcessPayment_AG(Payment_AG payment)
    {
        // Procesa el pago usando el método inyectado
        string paymentResult = paymentMethod.ProcessPayment_AG(payment.Amount, payment.User);
        
        // Muestra el resultado del pago en consola
        Console.WriteLine("=== RESUMEN DEL PAGO ===");
        Console.WriteLine(paymentResult);
        Console.WriteLine();

        // Envia la notificación y aplica la interfaz del método de notificación inyectado
        Console.WriteLine("=== ENVIANDO NOTIFICACIÓN ===");
        string notificationMessage = $"Su pago de ${payment.Amount} ha sido procesado exitosamente.";
        notificationChannel.SendNotification_AG(payment.User, notificationMessage);
        Console.WriteLine();
    }
}