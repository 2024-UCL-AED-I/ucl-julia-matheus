namespace RoguesGallery.Api.Services;

/// <summary>
/// Salva imagens enviadas via upload no diretório wwwroot/images/viloes/
/// e retorna a URL relativa para armazenar no banco.
///
/// NOTA DE PRODUÇÃO: arquivos locais não persistem em hospedagens stateless
/// (Railway, Render, etc.). Para produção, considere usar Cloudinary ou S3.
/// </summary>
public class ImageService(IWebHostEnvironment env, ILogger<ImageService> logger)
{
    private static readonly string[] ExtensoePermitidas = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private const long TamanhoMaximo = 5 * 1024 * 1024; // 5 MB

    public async Task<(bool Ok, string? Url, string? Erro)> SalvarAsync(IFormFile file, int vilaoId)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!ExtensoePermitidas.Contains(ext))
            return (false, null, $"Formato não suportado. Use: {string.Join(", ", ExtensoePermitidas)}");

        if (file.Length > TamanhoMaximo)
            return (false, null, "Imagem excede 5 MB.");

        var pasta = Path.Combine(env.WebRootPath, "images", "viloes");
        Directory.CreateDirectory(pasta);

        var nomeArquivo = $"vilao-{vilaoId}-{Guid.NewGuid():N}{ext}";
        var caminho     = Path.Combine(pasta, nomeArquivo);

        await using var stream = new FileStream(caminho, FileMode.Create);
        await file.CopyToAsync(stream);

        logger.LogInformation("Imagem salva: {Path}", caminho);
        return (true, $"/images/viloes/{nomeArquivo}", null);
    }
}
