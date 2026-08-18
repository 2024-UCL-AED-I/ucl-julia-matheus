namespace HealthAtlas.Api.Models;

/// <summary>
/// Classificação de doenças (viral, bacteriana, autoimune, cardiovascular...).
/// Fica em tabela própria — e não em enum fixo — para permitir adicionar novas
/// categorias no futuro sem alterar código ou gerar migration de schema.
/// </summary>
public class DiseaseCategory
{
    public int Id { get; set; }

    public required string Nome { get; set; }   // ex: "Viral"
    public required string Slug { get; set; }    // ex: "viral" — usado em filtros/URLs

    public List<Disease> Diseases { get; set; } = [];
}
