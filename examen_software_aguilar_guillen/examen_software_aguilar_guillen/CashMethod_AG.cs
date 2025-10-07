namespace examen_software_aguilar_guillen;

// Implementación concreta de pagos en efectivo 
public class CashMethod_AG : IMethod_AG
{
    // Procesa el pago en efectivo
    public string ProcessPayment_AG(decimal amount, string user)
    {
        // Simulación de procesamiento de pago en efectivo
        return $"Pago en efectivo de ${amount} recibido correctamente del usuario {user}";
    }
}