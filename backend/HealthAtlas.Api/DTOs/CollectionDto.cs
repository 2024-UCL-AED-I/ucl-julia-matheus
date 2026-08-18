namespace HealthAtlas.Api.DTOs;

public record CollectionDto(
    int Id,
    string Nome,
    string? Descricao,
    bool IsFavorita,
    DateTime CriadoEm,
    DateTime AtualizadoEm,
    List<DiseaseSummaryDto> Doencas
);

public record CollectionFormDto(string Nome, string? Descricao);
