namespace HealthAtlas.Api.Models;

/// <summary>
/// Associação doença↔sintoma. É uma entidade própria (e não many-to-many implícito)
/// porque carrega um dado extra: a frequência com que o sintoma aparece na doença.
/// </summary>
public class DiseaseSymptom
{
    public int Id { get; set; }

    public int DiseaseId { get; set; }
    public Disease Disease { get; set; } = null!;

    public int SymptomId { get; set; }
    public Symptom Symptom { get; set; } = null!;

    /// <summary>Ex: "Muito comum", "Comum", "Ocasional", "Raro". Texto livre e opcional
    /// de propósito — a frequência exata varia por fonte e não convém engessar em enum.</summary>
    public string? Frequencia { get; set; }
}
