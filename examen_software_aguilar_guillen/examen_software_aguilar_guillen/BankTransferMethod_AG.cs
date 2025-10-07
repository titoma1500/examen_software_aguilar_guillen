namespace examen_software_aguilar_guillen;

// Implementación concreta de pagos por transferencia bancaria 
public class BankTransferMethod_AG : IMethod_AG
{
    // Procesa el pago por transferencia bancaria
    public string ProcessPayment_AG(decimal amount, string user)
    {
        // Simulación de procesamiento de pago por transferencia
        return $"Transferencia bancaria de ${amount} procesada exitosamente para el usuario {user}";
    }
}