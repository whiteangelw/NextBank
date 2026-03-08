using NextBank.src.SimpleBank.Domain.Enums;

namespace NextBank.src.SimpleBank.Domain.Entities;

public class User
{
    public Guid Id { get; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string FullName { get; private set; }
    public Cpf Cpf { get; }
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; }

    public User(Guid id, string username, string passwordHash, string fullName, Cpf cpf, UserRole role)
    {

        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        FullName = fullName;
        Cpf = cpf;
        Role = role;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }
}
