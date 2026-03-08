namespace NextBank.src.SimpleBank.Domain.Entities;
using NextBank.src.SimpleBank.Domain.Enums;
public class Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public decimal Amount { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public string Description { get; init; }
    public TransactionType Type { get; init; }

    public Transaction(decimal amount, TransactionType type, string description)
    {
        Amount = amount;
        Type = type;
        Description = description;
    }
}
