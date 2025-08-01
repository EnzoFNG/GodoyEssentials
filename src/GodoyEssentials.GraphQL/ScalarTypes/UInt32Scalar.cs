using HotChocolate;
using HotChocolate.Language;
using HotChocolate.Types;

namespace GodoyEssentials.GraphQL.ScalarTypes;

public sealed class UInt32Scalar : ScalarType<uint, IntValueNode>
{
    public UInt32Scalar() : base("UInt32") { }

    public override IValueNode ParseResult(object? resultValue)
    {
        if (resultValue is uint uintValue)
        {
            return new IntValueNode(uintValue);
        }

        throw new ArgumentException("Expected a UInt32 value.");
    }

    protected override uint ParseLiteral(IntValueNode valueSyntax)
    {
        try
        {
            return Convert.ToUInt32(valueSyntax.Value);
        }
        catch (Exception ex)
        {
            throw new GraphQLException($"Erro ao converter '{valueSyntax.Value}' para UInt32.", ex);
        }
    }

    protected override IntValueNode ParseValue(uint runtimeValue)
    {
        return new IntValueNode(runtimeValue);
    }
}