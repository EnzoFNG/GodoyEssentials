using GodoyEssentials.Api.Primitives;
using QRCoder;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class QrCode : ValueObject<Url>
{
    private QrCode() { }

    private QrCode(Url url) : base()
    {
        Url = url;
        Validate();
    }

    public Url Url { get; private set; } = default!;

    public static QrCode Generate(string url, out string qrCodeSvg)
    {
        var urlObject = Url.Build(url);

        var qrCode = new QrCode(urlObject);

        // Geração do QR Code
        var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(qrCode.ToString(), QRCodeGenerator.ECCLevel.Q);

        // Geração do QR code em formato SVG
        var svgQRCode = new SvgQRCode(qrCodeData);
        qrCodeSvg = svgQRCode.GetGraphic(5); // O parâmetro 5 é o tamanho do código

        return qrCode;
    }

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires.IsUrl(Url, Key, URL_IS_INVALID_MESSAGE));
    }

    public override string ToString() => Url;
}