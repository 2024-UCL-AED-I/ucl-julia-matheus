using HealthAtlas.Api.Models;

namespace HealthAtlas.Api.DTOs;

public record DiseaseCategoryDto(int Id, string Nome, string Slug);

public record DiseaseSymptomDto(int SymptomId, string Nome, string? Frequencia);

public record DiseaseImageDto(
    int Id, string Url, DiseaseImageType Tipo, string? Legenda,
    string? FonteNome, string? FonteUrl
);

public record DiseaseReferenceDto(
    int Id, string Titulo, string? Instituicao, string? Url,
    DateOnly? DataConsulta, DateOnly? DataRevisaoConteudo
);

/// <summary>Indicadores qualitativos agrupados — ver <see cref="Models.Enums"/> para o porquê
/// de serem classificações textuais e não notas numéricas.</summary>
public record DiseaseIndicatorsDto(
    Severity Gravidade,
    Transmissibility Transmissibilidade,
    ComplicationRisk RiscoComplicacoes,
    MortalityLevel Mortalidade,
    Curability Curabilidade,
    Preventability Prevenibilidade,
    TreatmentAvailability DisponibilidadeTratamento,
    string? Nota
);

/// <summary>Card resumido — usado na listagem/busca.</summary>
public record DiseaseSummaryDto(
    int Id,
    string Nome,
    string? NomeCientifico,
    string DescricaoResumida,
    string? ImagemPrincipalUrl,
    bool IsFavorito,
    List<DiseaseCategoryDto> Categorias,
    Severity Gravidade,
    Transmissibility Transmissibilidade
);

/// <summary>Ficha completa da doença.</summary>
public record DiseaseDto(
    int Id,
    string Nome,
    string? NomeCientifico,
    string? OutrosNomes,
    string? Especialidade,
    string DescricaoResumida,
    string? Origem,
    string? Causa,
    string? AgenteCausador,
    string? FatoresDeRisco,
    string? FormaTransmissao,
    string? OrgaosSistemasAfetados,
    string? MetodosDiagnostico,
    string? Tratamento,
    string? Prevencao,
    string? Complicacoes,
    string? Prognostico,
    string? ImagemPrincipalUrl,
    bool IsFavorito,
    List<DiseaseCategoryDto> Categorias,
    List<DiseaseSymptomDto> Sintomas,
    List<DiseaseImageDto> Imagens,
    List<DiseaseReferenceDto> Referencias,
    DiseaseIndicatorsDto Indicadores
);

/// <summary>Entrada de criação/edição de doença.</summary>
public record DiseaseFormDto(
    string Nome,
    string? NomeCientifico,
    string? OutrosNomes,
    string? Especialidade,
    string DescricaoResumida,
    string? Origem,
    string? Causa,
    string? AgenteCausador,
    string? FatoresDeRisco,
    string? FormaTransmissao,
    string? OrgaosSistemasAfetados,
    string? MetodosDiagnostico,
    string? Tratamento,
    string? Prevencao,
    string? Complicacoes,
    string? Prognostico,
    string? ImagemPrincipalUrl,
    List<int> CategoriaIds,
    List<DiseaseSymptomFormItem> Sintomas,
    Severity Gravidade,
    Transmissibility Transmissibilidade,
    ComplicationRisk RiscoComplicacoes,
    MortalityLevel Mortalidade,
    Curability Curabilidade,
    Preventability Prevenibilidade,
    TreatmentAvailability DisponibilidadeTratamento,
    string? NotaIndicadores
);

/// <summary>Item de sintoma no form — identifica o sintoma pelo nome (cria se não existir).</summary>
public record DiseaseSymptomFormItem(string Nome, string? Frequencia);

public record DiseaseReferenceFormDto(
    string Titulo, string? Instituicao, string? Url,
    DateOnly? DataConsulta, DateOnly? DataRevisaoConteudo
);
