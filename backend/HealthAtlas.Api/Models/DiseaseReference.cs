namespace HealthAtlas.Api.Models;

/// <summary>
/// Fonte/referência médica usada para compor a ficha da doença. Cada doença pode
/// ter várias. Essencial para credibilidade do conteúdo — nunca geramos informação
/// médica sem referência rastreável.
/// </summary>
public class DiseaseReference
{
    public int Id { get; set; }

    public int DiseaseId { get; set; }
    public Disease Disease { get; set; } = null!;

    public required string Titulo { get; set; }       // ex: "Dengue and severe dengue — Fact sheet"
    public string? Instituicao { get; set; }           // ex: "OMS/WHO", "Ministério da Saúde"
    public string? Url { get; set; }
    public DateOnly? DataConsulta { get; set; }         // quando o conteúdo foi consultado por nós
    public DateOnly? DataRevisaoConteudo { get; set; }  // última revisão conhecida da fonte, se houver
}
