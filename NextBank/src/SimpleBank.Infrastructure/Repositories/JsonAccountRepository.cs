using System.Text.Json;
using NextBank.src.SimpleBank.Domain.Entities;
using NextBank.src.SimpleBank.Domain.Interfaces;

namespace NextBank.src.SimpleBank.Infrastructure.Repositories;

public class JsonAccountRepository : IAccountRepository
{
    private readonly string _filePath = "accounts.json";
    private List<Account> _accounts;

    public JsonAccountRepository()
    {
        _accounts = LoadFromFile();
    }

    public Account? GetByAccountNumber(string accountNumber) =>
        _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);

    public void Add(Account account)
    {
        _accounts.Add(account);
        SaveToFile();
    }

    public void Update(Account account)
    {
        var index = _accounts.FindIndex(a => a.Id == account.Id);
        if (index != -1)
        {
            _accounts[index] = account;
            SaveToFile();
        }
    }

    public IEnumerable<Account> GetAll() => _accounts;

    public Account? GetByUserId(Guid userId) =>
        _accounts.FirstOrDefault(a => a.UserId == userId);

    private void SaveToFile()
    {
        var json = JsonSerializer.Serialize(_accounts, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    private List<Account> LoadFromFile()
    {
        if (!File.Exists(_filePath)) return new List<Account>();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Account>>(json) ?? new List<Account>();
    }
}