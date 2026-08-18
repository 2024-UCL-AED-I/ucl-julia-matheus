namespace HealthAtlas.Api.Models;

/// <summary>
/// Ficha de uma doença — entidade central do Atlas. Conteúdo educacional; não
/// substitui diagnóstico profissional (ver aviso exibido no frontend).
/// </summary>
public class Disease
{
    public int Id { get; set; }

    // ── Identificação ────────────────────────────────────────────
    public required string Nome { get; set; }        // ex: "Dengue"
    public string? NomeCientifico { get; set; }        // ex: "Dengue virus (DENV 1–4)"
    public string? OutrosNomes { get; set; }            // ex: "Febre quebra-ossos"
    public string? Especialidade { get; set; }          // ex: "Infectologia"

    // ── Informações ──────────────────────────────────────────────
    public required string DescricaoResumida { get; set; }
    public string? Origem { get; set; }
    public string? Causa { get; set; }
    public string? AgenteCausador { get; set; }
    public string? FatoresDeRisco { get; set; }
    public string? FormaTransmissao { get; set; }
    public string? OrgaosSistemasAfetados { get; set; }
    public string? MetodosDiagnostico { get; set; }
    public string? Tratamento { get; set; }
    public string? Prevencao { get; set; }
    public string? Complicacoes { get; set; }
    public string? Prognostico { get; set; }

    // ── Indicadores qualitativos (ver Models/Enums.cs) ──────────────
    public Severity Gravidade { get; set; }
    public Transmissibility Transmissibilidade { get; set; }
    public ComplicationRisk RiscoComplicacoes { get; set; }
    public MortalityLevel Mortalidade { get; set; }
    public Curability Curabilidade { get; set; }
    public Preventability Prevenibilidade { get; set; }
    public TreatmentAvailability DisponibilidadeTratamento { get; set; }

    /// <summary>Nota curta e obrigatória explicando o contexto/limite dos indicadores
    /// acima para esta doença específica — evita leitura de "score" absoluto.</summary>
    public string? NotaIndicadores { get; set; }

    public string? ImagemPrincipalUrl { get; set; }

    public bool IsFavorito { get; set; }

    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }

    // ── Relacionamentos ──────────────────────────────────────────
    public List<DiseaseCategory> Categorias { get; set; } = [];
    public List<DiseaseSymptom> Sintomas { get; set; } = [];
    public List<DiseaseImage> Imagens { get; set; } = [];
    public List<DiseaseReference> Referencias { get; set; } = [];
    public List<CollectionDisease> ColecoesContendo { get; set; } = [];
}
