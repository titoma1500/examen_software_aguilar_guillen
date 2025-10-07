namespace examen_software_aguilar_guillen;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA DE PROCESAMIENTO DE PAGOS ===");
        Console.WriteLine();

        // Pagos inicializados 
        Payment_AG[] payments = {
            new Payment_AG(150.75m, "Juan Pérez", "Tarjeta de Crédito"),
            new Payment_AG(500.00m, "María García", "Transferencia Bancaria"),
            new Payment_AG(75.50m, "Carlos López", "Efectivo")
        };

        // Inicialización de los métodos de pago 
        IMethod_AG[] paymentMethods = {
            new CreditCardMethod_AG(),
            new BankTransferMethod_AG(),
            new CashMethod_AG()
        };

        // Inicialización de los canales de notificación
        INotification_AG[] notificationChannels = {
            new EmailNotification_AG(),
            new SmsNotification_AG(),
            new WhatsAppNotification_AG()
        };

        // Procesa cada pago con su método correspondiente y un canal de notificación
        for (int i = 0; i < payments.Length; i++)
        {
            Console.WriteLine($"--- PROCESANDO PAGO {i + 1} ---");

            // Crea un procesador de pago con sus interfaces inyectadas
            PaymentProcessor_AG processor = new PaymentProcessor_AG(
                paymentMethods[i],
                notificationChannels[i]
            );

            // Procesa el pago
            processor.ProcessPayment_AG(payments[i]);

            Console.WriteLine("=================================");
        }

        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }
}