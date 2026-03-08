
namespace NextBank.src.SimpleBank.Domain.Entities;

public record Cpf
{
    public string Value { get; init; }

    public Cpf(string value)
    {
        if (!IsValid(value))
            throw new ArgumentException("CPF deve conter exatamente 11 dígitos numéricos.");

        Value = value;
    }

    private static bool IsValid(string v) =>
        !string.IsNullOrWhiteSpace(v) && v.Length == 11 && v.All(char.IsDigit);

    public static implicit operator Cpf(string value) => new(value);
    public static implicit operator string(Cpf cpf) => cpf.Value;

    public override string ToString() => Value;
}
