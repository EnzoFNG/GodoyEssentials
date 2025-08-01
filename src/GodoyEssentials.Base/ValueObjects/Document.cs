using Flunt.Extensions.Br.Validations;
using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Api.Primitives;
using GodoyEssentials.Base.Enums;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class Document : ValueObject<Document>
{
    private Document() { }

    private Document(string number)
    {
        Number = number;
        Type = number.GetDocumentType();
        Validate();
    }

    public string Number { get; private set; } = string.Empty;
    public DocumentType Type { get; private set; }

    public static Document Create(string number)
        => new(number);

    public override string ToString() => GetFormattedDocument();

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires.IsCpfOrCnpj(Number, Key, CPF_OR_CNPJ_IS_INVALID_MESSAGE));
    }

    private string GetFormattedDocument()
    {
        var number = Convert.ToUInt64(Number);

        return Type switch
        {
            DocumentType.Cpf => number.ToString(@"000\.000\.000\-00"),
            DocumentType.Cnpj => number.ToString(@"00\.000\.000\/0000\-00"),
            _ => number.ToString()
        };
    }

    public static implicit operator string(Document document) => document.Number;
    public static implicit operator Document(string document) => Create(document);
}