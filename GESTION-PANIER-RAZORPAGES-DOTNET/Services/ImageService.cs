using Microsoft.AspNetCore.Http;

namespace WebApplication1.Services;

public class ImageService(IWebHostEnvironment environment)
{
    private static readonly HashSet<string> Extensions = [".jpg", ".jpeg", ".png", ".webp"];
    public string Enregistrer(IFormFile image)
    {
        if (image.Length == 0 || image.Length > 5 * 1024 * 1024) throw new InvalidOperationException("L'image doit peser entre 1 octet et 5 Mo.");
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!Extensions.Contains(extension)) throw new InvalidOperationException("Formats autorisés : JPG, JPEG, PNG et WEBP.");
        using var input = image.OpenReadStream();
        Span<byte> header = stackalloc byte[12];
        var read = input.Read(header);
        if (!SignatureValide(header[..read], extension)) throw new InvalidOperationException("La signature du fichier ne correspond pas à son extension.");
        var folder = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "storage");
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(folder, fileName);
        using var output = File.Create(path);
        input.Position = 0; input.CopyTo(output);
        return $"/storage/{fileName}";
    }
    private static bool SignatureValide(ReadOnlySpan<byte> b, string ext) => ext switch
    {
        ".jpg" or ".jpeg" => b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF,
        ".png" => b.Length >= 8 && b[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
        ".webp" => b.Length >= 12 && b[..4].SequenceEqual("RIFF"u8) && b[8..12].SequenceEqual("WEBP"u8),
        _ => false
    };
}
