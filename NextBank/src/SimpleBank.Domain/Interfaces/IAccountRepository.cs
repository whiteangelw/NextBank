
using NextBank.src.SimpleBank.Domain.Entities;

namespace NextBank.src.SimpleBank.Domain.Interfaces;

public interface IAccountRepository
{
    Account? GetByAccountNumber(string accountNumber);
    Account? GetByUserId(Guid userId);
    void Add(Account account);
    void Update(Account account);
    IEnumerable<Account> GetAll();
}
