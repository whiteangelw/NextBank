
namespace NextBank.src.SimpleBank.Domain.Exceptions;

public class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal AttemptedAmount { get; }

    public InsufficientFundsException(decimal balance, decimal attempted)
        : base($"Saldo insuficiente: tentativa de sacar {attempted:C}, mas o saldo é de {balance:C}.")
    {
        CurrentBalance = balance;
        AttemptedAmount = attempted;
    }
}
