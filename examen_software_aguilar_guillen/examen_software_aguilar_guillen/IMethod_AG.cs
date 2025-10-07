namespace examen_software_aguilar_guillen;

// Interfaz para métodos de pago 
public interface IMethod_AG
{
    // Procesa el pago y retorna un resultado en texto
    string ProcessPayment_AG(decimal amount, string user);
}
