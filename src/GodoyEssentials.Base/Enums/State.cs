using Ardalis.SmartEnum;

namespace GodoyEssentials.Base.Enums;

public sealed class State(string name, string value)
    : SmartEnum<State, string>(name, value)
{
    public static readonly State Acre = new("Acre", "AC");
    public static readonly State Alagoas = new("Alagoas", "AL");
    public static readonly State Amapa = new("Amapá", "AP");
    public static readonly State Amazonas = new("Amazonas", "AM");
    public static readonly State Bahia = new("Bahia", "BA");
    public static readonly State Ceara = new("Ceará", "CE");
    public static readonly State DistritoFederal = new("Distrito Federal", "DF");
    public static readonly State EspiritoSanto = new("Espírito Santo", "ES");
    public static readonly State Goias = new("Goiás", "GO");
    public static readonly State Maranhao = new("Maranhão", "MA");
    public static readonly State MatoGrosso = new("Mato Grosso", "MT");
    public static readonly State MatoGrossoDoSul = new("Mato Grosso do Sul", "MS");
    public static readonly State MinasGerais = new("Minas Gerais", "MG");
    public static readonly State Para = new("Pará", "PA");
    public static readonly State Paraiba = new("Paraíba", "Pb");
    public static readonly State Parana = new("Paraná", "PR");
    public static readonly State Pernambuco = new("Pernambuco", "PE");
    public static readonly State Piaui = new("Piauí", "PI");
    public static readonly State RioDeJaneiro = new("Rio de Janeiro", "RJ");
    public static readonly State RioGrandeDoNorte = new("Rio Grande do Norte", "RN");
    public static readonly State RioGrandeDoSul = new("Rio Grande do Sul", "RS");
    public static readonly State Rondonia = new("Rondônia", "RO");
    public static readonly State Roraima = new("Roraima", "RR");
    public static readonly State SantaCatarina = new("Santa Catarina", "SC");
    public static readonly State SaoPaulo = new("São Paulo", "SP");
    public static readonly State Sergipe = new("Sergipe", "SE");
    public static readonly State Tocantins = new("Tocantins", "TO");

    public static State FromValueOrName(string text)
    {
        var state = (FromValue(text.ToUpper()) ?? FromName(text, true))
            ?? throw new InvalidDataException(STATE_IS_INVALID_MESSAGE);

        return state;
    }

    public static implicit operator string(State state) => state.Name;

    public override string ToString() => Name;
}