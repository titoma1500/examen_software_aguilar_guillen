namespace examen_software_aguilar_guillen;

// Implementación concreta de pagos con tarjeta de crédito 
public class CreditCardMethod_AG : IMethod_AG
{
    // Procesa el pago con tarjeta de crédito
    public string ProcessPayment_AG(decimal amount, string user)
    {
        // Simulación de procesamiento de pago con tarjeta
        return $"Pago de ${amount} procesado exitosamente con tarjeta de crédito para el usuario {user}";
    }
}