using Ardalis.SmartEnum;

namespace GodoyEssentials.Base.Enums;

public sealed class FileExtension : SmartEnum<FileExtension>
{
    public static readonly FileExtension PDF = new("PDF", 1, ".pdf", "application/pdf");
    public static readonly FileExtension JPG = new("JPG", 2, ".jpg", "image/jpeg");
    public static readonly FileExtension PNG = new("PNG", 3, ".png", "image/png");
    public static readonly FileExtension GIF = new("GIF", 4, ".gif", "image/gif");
    public static readonly FileExtension BMP = new("BMP", 5, ".bmp", "image/bmp");
    public static readonly FileExtension TIFF = new("TIFF", 6, ".tiff", "image/tiff");
    public static readonly FileExtension WEBP = new("WEBP", 7, ".webp", "image/webp");
    public static readonly FileExtension SVG = new("SVG", 8, ".svg", "image/svg+xml");

    public string Extension { get; }
    public string MimeType { get; }

    private FileExtension(string name, int value, string extension, string mimeType)
        : base(name, value)
    {
        Extension = extension;
        MimeType = mimeType;
    }

    public static string[] GetFileExtensions()
    {
        return List.Select(e => e.Extension).ToArray();
    }

    public static string GetListedFileExtensions()
    {
        return string.Join(",", List.Select(e => e.Name));
    }

    public static string GetMimeTypeByExtension(string extension)
    {
        return List.FirstOrDefault(e => e.Extension.Equals(extension, StringComparison.OrdinalIgnoreCase))?.MimeType
               ?? "application/octet-stream";
    }
}