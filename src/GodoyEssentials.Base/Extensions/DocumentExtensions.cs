using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Base.Enums;
using GodoyEssentials.Base.ValueObjects;

namespace GodoyEssentials.Base.Extensions;

public static class DocumentExtensions
{
    private const string CPF_REPLACEMENT = "$1.$2.$3-$4";
    private const string CNPJ_REPLACEMENT = "$1.$2.$3/$4-$5";

    public static string ToFormattedString(this Document cpf, DocumentType documentType)
    {
        return documentType is DocumentType.Cpf
            ? cpf.ToFormattedCpf()
            : cpf.ToFormattedCnpj();
    }

    private static string ToFormattedCpf(this Document cpf)
    {
        var cpfNumber = cpf.Number;
        var cleaned = cpfNumber.GetCleanNumber();

        return FormatCpfNumber().Replace(cleaned, CPF_REPLACEMENT);
    }

    private static string ToFormattedCnpj(this Document cnpj)
    {
        var cnpjNumber = cnpj.Number;
        var cleaned = cnpjNumber.GetCleanNumber();

        return FormatCnpjNumber().Replace(cleaned, CNPJ_REPLACEMENT);
    }
}