namespace RoguesGallery.Api.DTOs;

/// <summary>Saída da API — o que o React recebe.</summary>
public record VilaoDto(
    int     Id,
    string  NomeVilao,
    string? Nome,
    string? Idade,
    string? Ocupacao,
    string? Formacao,
    string? Relacoes,
    string? Curiosidades,
    string? Equipamentos,
    string? Fraquezas,
    string? ImageUrl,
    string? NomeEmIngles,
    bool    IsFavorito,
    List<string> Poderes
);

/// <summary>Entrada da API — criação e edição de vilão.</summary>
public record VilaoFormDto(
    string       NomeVilao,
    string?      Nome,
    string?      Idade,
    string?      Ocupacao,
    string?      Formacao,
    string?      Relacoes,
    string?      Curiosidades,
    string?      Equipamentos,
    string?      Fraquezas,
    string?      ImageUrl,
    string?      NomeEmIngles,
    List<string> Poderes
);
