using NextBank.src.SimpleBank.Domain.Interfaces;

namespace NextBank.src.SimpleBank.Application.Services;

public class BankService
{
    private readonly IAccountRepository _repository;

    public BankService(IAccountRepository repository)
    {
        _repository = repository;
    }

    public void PerformDeposit(string accountNumber, decimal amount)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
                      ?? throw new Exception("Conta não encontrada.");

        account.Deposit(amount);
        _repository.Update(account);
    }

    public void PerformTransfer(string originNumber, string destinationNumber, decimal amount)
    {
        var origin = _repository.GetByAccountNumber(originNumber)
                     ?? throw new Exception("Conta de origem não encontrada.");
        var destination = _repository.GetByAccountNumber(destinationNumber)
                          ?? throw new Exception("Conta de destino não encontrada.");

        origin.Transfer(amount, destination);

        _repository.Update(origin);
        _repository.Update(destination);
    }
}