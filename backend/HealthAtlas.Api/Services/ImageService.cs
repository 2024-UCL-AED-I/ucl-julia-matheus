namespace HealthAtlas.Api.Services;

/// <summary>
/// Salva imagens enviadas via upload no diretório wwwroot/images/diseases/
/// e retorna a URL relativa para armazenar no banco.
///
/// Cadastro manual é o único caminho de imagens no MVP. A arquitetura (campos
/// FonteNome/FonteUrl em DiseaseImage) já prevê registrar imagens vindas de
/// fontes confiáveis (bancos de imagens médicas de instituições reconhecidas),
/// mas a integração automática com essas fontes fica para uma iteração futura —
/// evita usar imagens sem checagem de licença/direito de uso.
///
/// NOTA DE PRODUÇÃO: arquivos locais não persistem em hospedagens stateless
/// (Render, etc.). Para produção, considere Cloudinary ou S3 — mesma ressalva
/// já feita no ImageService do Rogues Gallery.
/// </summary>
public class ImageService(IWebHostEnvironment env, ILogger<ImageService> logger)
{
    private static readonly string[] ExtensoesPermitidas = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private const long TamanhoMaximo = 5 * 1024 * 1024; // 5 MB

    public async Task<(bool Ok, string? Url, string? Erro)> SalvarAsync(IFormFile file, int diseaseId)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!ExtensoesPermitidas.Contains(ext))
            return (false, null, $"Formato não suportado. Use: {string.Join(", ", ExtensoesPermitidas)}");

        if (file.Length > TamanhoMaximo)
            return (false, null, "Imagem excede 5 MB.");

        var pasta = Path.Combine(env.WebRootPath, "images", "diseases");
        Directory.CreateDirectory(pasta);

        var nomeArquivo = $"disease-{diseaseId}-{Guid.NewGuid():N}{ext}";
        var caminho     = Path.Combine(pasta, nomeArquivo);

        await using var stream = new FileStream(caminho, FileMode.Create);
        await file.CopyToAsync(stream);

        logger.LogInformation("Imagem salva: {Path}", caminho);
        return (true, $"/images/diseases/{nomeArquivo}", null);
    }
}
