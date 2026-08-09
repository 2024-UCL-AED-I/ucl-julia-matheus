using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace RoguesGallery.Api.Services;

/// <summary>
/// Busca imagens oficiais na Marvel Developer API.
/// Configuração: adicione Marvel:PublicKey e Marvel:PrivateKey ao appsettings.json
/// (ou User Secrets). Cadastro gratuito em https://developer.marvel.com
/// </summary>
public class MarvelService(HttpClient http, IConfiguration config, ILogger<MarvelService> logger)
{
    public async Task<string?> GetCharacterImageAsync(string characterName)
    {
        var publicKey  = config["Marvel:PublicKey"];
        var privateKey = config["Marvel:PrivateKey"];

        if (string.IsNullOrEmpty(publicKey) || string.IsNullOrEmpty(privateKey))
        {
            logger.LogWarning("Marvel API não configurada. Defina Marvel:PublicKey e Marvel:PrivateKey.");
            return null;
        }

        var ts   = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var hash = Md5(ts + privateKey + publicKey);
        var url  = $"https://gateway.marvel.com/v1/public/characters"
                 + $"?name={Uri.EscapeDataString(characterName)}"
                 + $"&apikey={publicKey}&ts={ts}&hash={hash}";

        try
        {
            var response = await http.GetFromJsonAsync<MarvelResponse>(url);
            var thumbnail = response?.Data?.Results?.FirstOrDefault()?.Thumbnail;

            if (thumbnail is null) return null;

            return $"{thumbnail.Path}.{thumbnail.Extension}";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao buscar '{Name}' na Marvel API.", characterName);
            return null;
        }
    }

    private static string Md5(string input)
    {
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    // ──────────────────────────────────────────
    // Modelos internos para desserializar a resposta da Marvel API
    // ──────────────────────────────────────────
    private sealed record MarvelResponse(MarvelData? Data);
    private sealed record MarvelData([property: JsonPropertyName("results")] List<MarvelCharacter>? Results);
    private sealed record MarvelCharacter(MarvelThumbnail? Thumbnail);
    private sealed record MarvelThumbnail(string? Path, string? Extension);
}
