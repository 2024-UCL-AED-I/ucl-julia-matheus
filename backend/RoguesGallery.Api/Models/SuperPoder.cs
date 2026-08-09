namespace RoguesGallery.Api.Models;

public class SuperPoder
{
    public int Id { get; set; }
    public int VilaoId { get; set; }

    public required string Nome { get; set; }
    public string? Descricao { get; set; }

    public Vilao Vilao { get; set; } = null!;
}
