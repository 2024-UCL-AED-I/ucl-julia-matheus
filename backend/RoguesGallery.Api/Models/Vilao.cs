namespace RoguesGallery.Api.Models;

public class Vilao
{
    public int Id { get; set; }

    public required string NomeVilao { get; set; }   // ex: "Duende Verde"
    public string? Nome { get; set; }                // nome civil, ex: "Norman Osborn"
    public string? Idade { get; set; }
    public string? Ocupacao { get; set; }

    // campos do nó "extras" do JSON original
    public string? Formacao { get; set; }
    public string? Relacoes { get; set; }
    public string? Curiosidades { get; set; }

    // campos do nó "informacoes_do_vilao" — antes ignorados, agora mapeados
    public string? Equipamentos { get; set; }
    public string? Fraquezas { get; set; }

    // imagem e integração Marvel
    public string? ImageUrl { get; set; }
    public string? NomeEmIngles { get; set; }        // usado na busca da Marvel API

    public bool IsFavorito { get; set; }

    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }

    public List<SuperPoder> Poderes { get; set; } = [];
}
