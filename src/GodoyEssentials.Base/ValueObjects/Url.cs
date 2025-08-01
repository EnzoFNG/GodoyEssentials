using GodoyEssentials.Api.Primitives;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class Url : ValueObject<Url>
{
    private Url() { }

    private Url(string uri)
    {
        Uri = uri;
        Validate();
    }

    public string Uri { get; private set; } = string.Empty;

    public static Url Build(string uri)
    {
        var url = new Url(uri);

        return url;
    }

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires.IsUrl(Uri, Key, URL_IS_INVALID_MESSAGE));
    }

    public static implicit operator string(Url url) => url.Uri;
    public static implicit operator Url(string value) => Build(value);

    public override string ToString() => Uri;
}