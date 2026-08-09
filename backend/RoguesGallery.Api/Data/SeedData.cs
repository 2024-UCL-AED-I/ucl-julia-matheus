using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RoguesGallery.Api.Models;

namespace RoguesGallery.Api.Data;

/// <summary>
/// Popula o banco com os vilões do lista_vilao.json na primeira execução.
/// Migra todos os campos — inclusive equipamentos e fraquezas, antes ignorados.
/// </summary>
public static class SeedData
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AppDbContext>();
        var logger = services.GetRequiredService<ILogger<AppDbContext>>();

        // Cria o schema sem migrations (adequado para desenvolvimento)
        await context.Database.EnsureCreatedAsync();

        if (await context.Viloes.AnyAsync())
        {
            logger.LogInformation("Banco já populado — seed ignorado.");
            return;
        }

        var config = services.GetRequiredService<IConfiguration>();
        var jsonPath = LocalizarJson(config);

        if (jsonPath is null)
        {
            logger.LogWarning("lista_vilao.json não encontrado. Banco criado vazio.");
            return;
        }

        logger.LogInformation("Lendo seed de '{Path}'.", jsonPath);

        var json = await File.ReadAllTextAsync(jsonPath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var fonte = JsonSerializer.Deserialize<List<VilaoJson>>(json, options);

        if (fonte is null || fonte.Count == 0) return;

        var agora = DateTime.UtcNow;

        foreach (var v in fonte)
        {
            if (string.IsNullOrWhiteSpace(v.NomeVilao)) continue;

            context.Viloes.Add(new Vilao
            {
                NomeVilao     = v.NomeVilao,
                Nome          = v.Nome,
                Idade         = v.Idade,
                Ocupacao      = v.Ocupacao,
                Formacao      = v.Extras?.Formacao,
                Relacoes      = v.Extras?.Relacoes,
                Curiosidades  = v.Extras?.Curiosidades,
                Equipamentos  = v.InformacoesDoVilao?.Equipamentos,   // campo antes perdido
                Fraquezas     = v.InformacoesDoVilao?.Fraquezas,      // campo antes perdido
                IsFavorito    = false,
                CriadoEm     = agora,
                AtualizadoEm = agora,
                Poderes       = (v.Superpoderes ?? [])
                                .Select(nome => new SuperPoder { Nome = nome })
                                .ToList(),
            });
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Seed concluído: {Total} vilões importados.", fonte.Count);
    }

    /// <summary>
    /// Procura o lista_vilao.json em vários locais, para funcionar tanto em
    /// desenvolvimento (repositório) quanto em container (arquivo copiado ao lado do app).
    /// Pode ser sobrescrito pela configuração "SeedFilePath" (ou env var SeedFilePath).
    /// </summary>
    private static string? LocalizarJson(IConfiguration config)
    {
        var candidatos = new List<string>();

        // 1. Caminho explícito por configuração / variável de ambiente
        var configurado = config["SeedFilePath"];
        if (!string.IsNullOrWhiteSpace(configurado))
            candidatos.Add(configurado);

        // 2. Ao lado do executável (imagem Docker)
        candidatos.Add(Path.Combine(AppContext.BaseDirectory, "lista_vilao.json"));

        // 3. Subindo a árvore de diretórios até a raiz do repositório
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 8 && dir is not null; i++, dir = dir.Parent)
            candidatos.Add(Path.Combine(dir.FullName, "lista_vilao.json"));

        return candidatos.FirstOrDefault(File.Exists);
    }

    // ──────────────────────────────────────────────
    // Tipos usados apenas para ler o JSON original
    // ──────────────────────────────────────────────
    private sealed class VilaoJson
    {
        [JsonPropertyName("nome_vilao")]          public string? NomeVilao { get; set; }
        [JsonPropertyName("nome")]                public string? Nome { get; set; }
        [JsonPropertyName("idade")]               public string? Idade { get; set; }
        [JsonPropertyName("ocupacao")]            public string? Ocupacao { get; set; }
        [JsonPropertyName("superpoderes")]        public List<string>? Superpoderes { get; set; }
        [JsonPropertyName("extras")]              public ExtrasJson? Extras { get; set; }
        [JsonPropertyName("informacoes_do_vilao")] public InformacoesJson? InformacoesDoVilao { get; set; }
    }

    private sealed class ExtrasJson
    {
        [JsonPropertyName("formacao")]     public string? Formacao { get; set; }
        [JsonPropertyName("relacoes")]     public string? Relacoes { get; set; }
        [JsonPropertyName("curiosidades")] public string? Curiosidades { get; set; }
    }

    private sealed class InformacoesJson
    {
        [JsonPropertyName("equipamentos")] public string? Equipamentos { get; set; }
        [JsonPropertyName("fraquezas")]    public string? Fraquezas { get; set; }
    }
}
