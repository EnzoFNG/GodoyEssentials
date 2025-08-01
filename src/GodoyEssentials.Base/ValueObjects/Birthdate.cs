using GodoyEssentials.Api.Primitives;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class Birthdate : ValueObject<Birthdate>
{
    private static string MINIMUM_AGE_MESSAGE => $"A idade informada é inválida. A idade mínima requerida é de {MINIMUM_AGE} anos.";
    private const int MINIMUM_AGE = 18;

    private Birthdate() { }

    private Birthdate(DateOnly date)
    {
        Date = date;
        Validate();
    }

    public DateOnly Date { get; private set; }

    public static Birthdate Create(DateOnly date) => new(date);

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires.IsTrue(GetAge() >= 18, Key, MINIMUM_AGE_MESSAGE));
    }

    public int GetAge()
    {
        var now = DateTime.UtcNow;
        var age = now.Year - Date.Year;

        return now.DayOfYear >= Date.DayOfYear
            ? age
            : age - 1;
    }

    public override string ToString() => Date.ToString("dd/MM/yyyy");
}