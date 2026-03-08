
namespace NextBank.src.SimpleBank.Infrastructure.Security;

public static class PasswordHasher
{
    // Transforma senha em Hash
    public static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    // Verifica se a senha digitada bate com o Hash salvo
    public static bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}