using NextBank.src.SimpleBank.Domain.Enums;
using NextBank.src.SimpleBank.Domain.Exceptions;

namespace NextBank.src.SimpleBank.Domain.Entities;

public class Account
{
    public Guid Id { get; init; } // Identificador único da conta.
    public string AccountNumber { get; init; } // O número da conta (ex: "0001-X"). Use string para manter zeros à esquerda ou dígitos verificadores.
    public Guid UserId { get; init; } // Esta é a sua Chave Estrangeira. Ela liga a conta ao usuário dono dela.
    public decimal Balance { get; private set; } // Saldo (O saldo só pode ser alterado pelos métodos Deposit e Withdraw da própria classe.)
    public DateTime CreatedAt { get; init; } // Registro de abertura.

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();
    // IReadOnlyCollection impede que alguém de fora use um .Add() na lista sem passar pelos métodos de validação da conta.

    public Account(Guid userId, string accountNumber)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        AccountNumber = accountNumber;
        Balance = 0; // Toda conta começa zerada ou com depósito inicial
        CreatedAt = DateTime.UtcNow;
    }

    public void Deposit(decimal amount, string description = "Depósito em dinheiro", TransactionType type = TransactionType.Deposit)
    {
        if (amount <= 0) throw new ArgumentException("O valor do depósito deve ser positivo.");

        Balance += amount;
        _transactions.Add(new Transaction(amount, type, description));
    }

    public void Withdraw(decimal amount, string description = "Saque", TransactionType type = TransactionType.Withdraw)
    {
        if (amount > Balance)
            throw new InsufficientFundsException(Balance, amount);
        if (amount <= 0) 
            throw new ArgumentException("O valor do saque deve ser positivo.");

        Balance -= amount;
        _transactions.Add(new Transaction(amount, type, description));
    }

    public void Transfer(decimal amount, Account destination)
    {
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        if (destination.Id == this.Id) throw new InvalidOperationException("Não é possível transferir para a mesma conta.");

        // Registra a saída na conta de origem como TransferOut
        this.Withdraw(amount, $"Transferência enviada para: {destination.AccountNumber}", TransactionType.TransferOut);

        // Registra a entrada na conta de destino como TransferIn
        destination.Deposit(amount, $"Transferência recebida de: {this.AccountNumber}", TransactionType.TransferIn);
    }
   
}