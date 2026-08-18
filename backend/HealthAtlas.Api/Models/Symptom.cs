namespace HealthAtlas.Api.Models;

/// <summary>
/// Sintoma reutilizável entre doenças — permite buscar "doenças que causam febre",
/// por exemplo, sem depender de texto livre.
/// </summary>
public class Symptom
{
    public int Id { get; set; }

    public required string Nome { get; set; }   // ex: "Febre alta"

    public List<DiseaseSymptom> DiseaseSymptoms { get; set; } = [];
}
