namespace HealthAtlas.Api.Models;

/// <summary>
/// Agrupamento livre de doenças criado pelo usuário — "playlist de estudo"
/// (ex: "Doenças para prova de Microbiologia", "Estudar esta semana").
/// </summary>
public class Collection
{
    public int Id { get; set; }

    public required string Nome { get; set; }
    public string? Descricao { get; set; }
    public bool IsFavorita { get; set; }

    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }

    public List<CollectionDisease> Items { get; set; } = [];
}
