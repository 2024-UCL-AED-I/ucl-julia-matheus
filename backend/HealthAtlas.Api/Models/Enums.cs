namespace HealthAtlas.Api.Models;

/// <summary>
/// Indicadores "de ficha de personagem" da doença.
///
/// IMPORTANTE: estas são classificações QUALITATIVAS e didáticas, não métricas
/// clínicas numéricas. Não existe uma forma cientificamente válida de resumir
/// gravidade, transmissibilidade, mortalidade etc. em um único número — cada uma
/// dessas grandezas varia com o paciente, o contexto epidemiológico, o acesso a
/// tratamento e muitos outros fatores. Por isso usamos escalas textuais de poucos
/// níveis, sempre acompanhadas de uma nota explicativa (<see cref="Disease.NotaIndicadores"/>).
/// </summary>
public enum Severity
{
    Leve,
    Moderada,
    Grave,
    Variavel,
}

public enum Transmissibility
{
    NaoTransmissivel,
    Baixa,
    Moderada,
    Alta,
}

public enum ComplicationRisk
{
    Baixo,
    Moderado,
    Alto,
    Variavel,
}

/// <summary>
/// Classificação qualitativa de mortalidade — nunca uma taxa numérica, já que
/// taxas reais de mortalidade dependem fortemente de contexto (acesso a saúde,
/// cepa, faixa etária, comorbidades) e mudam com o tempo.
/// </summary>
public enum MortalityLevel
{
    Baixa,
    Moderada,
    Alta,
    VariavelConformeContexto,
}

public enum Curability
{
    Curavel,
    TratavelSemCuraDefinitiva,
    ControlavelComTratamento,
    SemTratamentoEspecifico,
}

public enum Preventability
{
    Prevenivel,
    ParcialmentePrevenivel,
    NaoPrevenivel,
}

public enum TreatmentAvailability
{
    DisponivelEAcessivel,
    DisponivelComAcessoLimitado,
    ApenasSuporteSintomatico,
}

public enum DiseaseImageType
{
    ManifestacaoClinica,
    Microscopia,
    AgenteInfeccioso,
    OrgaoAfetado,
    Diagrama,
    Exame,
    IlustracaoMedica,
    Outra,
}
