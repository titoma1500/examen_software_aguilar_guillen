namespace examen_software_aguilar_guillen;

// Clase de Pago
public class Payment_AG
{
    public decimal Amount { get; set; }
    public string User { get; set; }
    public string PaymentType { get; set; }

    // Constructor para inicializar un pago
    public Payment_AG(decimal amount, string user, string paymentType)
    {
        Amount = amount;
        User = user;
        PaymentType = paymentType;
    }
}