namespace examen_software_aguilar_guillen;

// Interfaz para métodos de pago (Principio de Open/Closed y Responsabilidad Única)
public interface IMethod_AG
{
    // Procesa el pago y retorna un resultado en texto
    string ProcessPayment_AG(decimal amount, string user);
}
