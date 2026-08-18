namespace HealthAtlas.Api.Models;

/// <summary>Item de uma coleção — associação doença↔coleção, com data de inclusão.</summary>
public class CollectionDisease
{
    public int Id { get; set; }

    public int CollectionId { get; set; }
    public Collection Collection { get; set; } = null!;

    public int DiseaseId { get; set; }
    public Disease Disease { get; set; } = null!;

    public DateTime AdicionadoEm { get; set; }
}
