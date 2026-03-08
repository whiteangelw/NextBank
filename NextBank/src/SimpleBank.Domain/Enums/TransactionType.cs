
namespace NextBank.src.SimpleBank.Domain.Enums;

public enum TransactionType
{
    Deposit = 1,      // Entrada de dinheiro (Crédito)
    Withdraw = 2,     // Saída de dinheiro (Débito)
    TransferIn = 3,   // Recebeu uma transferência
    TransferOut = 4,  // Enviou uma transferência
    Payment = 5       // Pagamento de boleto/serviço
}
