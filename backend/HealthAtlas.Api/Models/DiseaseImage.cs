namespace HealthAtlas.Api.Models;

/// <summary>
/// Imagem relacionada à doença (manifestação clínica, microscopia, agente, diagrama...).
/// Suporta tanto uploads manuais (Url relativa em wwwroot/images) quanto, futuramente,
/// imagens de fontes confiáveis (Url absoluta) — por isso os campos de atribuição.
/// </summary>
public class DiseaseImage
{
    public int Id { get; set; }

    public int DiseaseId { get; set; }
    public Disease Disease { get; set; } = null!;

    public required string Url { get; set; }
    public DiseaseImageType Tipo { get; set; } = DiseaseImageType.Outra;
    public string? Legenda { get; set; }

    // Atribuição da imagem — importante por questões de direitos de uso.
    public string? FonteNome { get; set; }   // ex: "CDC Public Health Image Library"
    public string? FonteUrl { get; set; }

    public DateTime CriadoEm { get; set; }
}
