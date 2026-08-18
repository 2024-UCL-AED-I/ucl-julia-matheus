using Microsoft.EntityFrameworkCore;
using HealthAtlas.Api.Models;

namespace HealthAtlas.Api.Data;

/// <summary>
/// Popula o banco com uma base pequena (8 doenças) na primeira execução — o
/// suficiente para validar interface e arquitetura, cobrindo categorias
/// diferentes (viral, bacteriana, fúngica, parasitária, autoimune/metabólica,
/// cardiovascular, respiratória, genética).
///
/// Conteúdo médico resumido a partir de fontes reconhecidas (OMS, CDC, Ministério
/// da Saúde) — cada doença carrega suas referências em <see cref="DiseaseReference"/>.
/// Datas de revisão de conteúdo das fontes originais não foram confirmadas uma a
/// uma, por isso ficam em branco (null) em vez de inventadas; apenas a data de
/// consulta (quando este seed foi escrito) é registrada.
/// </summary>
public static class SeedData
{
    private static readonly DateOnly DataConsulta = new(2026, 8, 18);

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AppDbContext>();
        var logger = services.GetRequiredService<ILogger<AppDbContext>>();

        // Cria o schema sem migrations (adequado para desenvolvimento/MVP,
        // mesma abordagem usada em RoguesGallery.Api.Data.SeedData).
        await context.Database.EnsureCreatedAsync();

        if (await context.Diseases.AnyAsync())
        {
            logger.LogInformation("Banco já populado — seed ignorado.");
            return;
        }

        var categorias = await CriarCategoriasAsync(context);
        var agora = DateTime.UtcNow;

        var doencas = new Func<Dictionary<string, DiseaseCategory>, DateTime, Disease>[]
        {
            Dengue, Tuberculose, Candidiase, Malaria,
            DiabetesTipo1, HipertensaoArterial, Asma, AnemiaFalciforme,
        }.Select(montar => montar(categorias, agora)).ToList();

        // Vários sintomas se repetem entre doenças (ex: "Fadiga", "Náusea e vômito").
        // Cada montador cria um Symptom "solto" só com o nome — aqui deduplicamos
        // por nome para não violar a constraint de unicidade de Symptoms.Nome.
        var sintomasUnicos = new Dictionary<string, Symptom>();
        foreach (var ds in doencas.SelectMany(d => d.Sintomas))
        {
            if (!sintomasUnicos.TryGetValue(ds.Symptom.Nome, out var existente))
                sintomasUnicos[ds.Symptom.Nome] = existente = ds.Symptom;

            ds.Symptom = existente;
        }

        context.Diseases.AddRange(doencas);
        await context.SaveChangesAsync();
        logger.LogInformation("Seed concluído: 8 doenças importadas.");
    }

    private static async Task<Dictionary<string, DiseaseCategory>> CriarCategoriasAsync(AppDbContext context)
    {
        // Slugs cobrem as classificações pedidas no MVP; novas podem ser
        // adicionadas depois sem alterar código (ver Models/DiseaseCategory.cs).
        var nomes = new (string Nome, string Slug)[]
        {
            ("Viral", "viral"),
            ("Bacteriana", "bacteriana"),
            ("Fúngica", "fungica"),
            ("Parasitária", "parasitaria"),
            ("Genética", "genetica"),
            ("Autoimune", "autoimune"),
            ("Neurológica", "neurologica"),
            ("Cardiovascular", "cardiovascular"),
            ("Respiratória", "respiratoria"),
            ("Dermatológica", "dermatologica"),
            ("Metabólica", "metabolica"),
            ("Oncológica", "oncologica"),
            ("Hematológica", "hematologica"),
            ("Endócrina", "endocrina"),
        };

        var categorias = nomes.Select(n => new DiseaseCategory { Nome = n.Nome, Slug = n.Slug }).ToList();
        context.DiseaseCategories.AddRange(categorias);
        await context.SaveChangesAsync();

        return categorias.ToDictionary(c => c.Slug);
    }

    // ────────────────────────────────────────────────────────────────
    // Helpers de montagem
    // ────────────────────────────────────────────────────────────────
    private static DiseaseSymptom Sintoma(string nome, string? frequencia = null) =>
        new() { Symptom = new Symptom { Nome = nome }, Frequencia = frequencia };

    private static DiseaseReference Referencia(string titulo, string instituicao, string url) =>
        new() { Titulo = titulo, Instituicao = instituicao, Url = url, DataConsulta = DataConsulta };

    // ────────────────────────────────────────────────────────────────
    // 1. Dengue — viral
    // ────────────────────────────────────────────────────────────────
    private static Disease Dengue(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Dengue",
        NomeCientifico = "Dengue (vírus DENV-1 a DENV-4, gênero Orthoflavivirus)",
        OutrosNomes = "Febre quebra-ossos",
        Especialidade = "Infectologia",
        DescricaoResumida = "Doença viral aguda transmitida pela picada de mosquitos Aedes infectados, comum em regiões tropicais e subtropicais. A maioria dos casos é leve a moderada, mas uma parcela pode evoluir para dengue grave.",
        Origem = "Vírus da família Flaviviridae, com quatro sorotipos (DENV-1 a DENV-4); circula há séculos em regiões tropicais e se espalhou globalmente com a urbanização e o transporte do mosquito vetor.",
        Causa = "Infecção pelo vírus da dengue.",
        AgenteCausador = "Vírus da dengue (DENV), transmitido pelo mosquito Aedes aegypti (principal vetor) e Aedes albopictus.",
        FatoresDeRisco = "Viver ou viajar para áreas com transmissão ativa, presença de criadouros do mosquito próximos à moradia, infecção prévia por outro sorotipo (aumenta risco de forma grave em nova infecção).",
        FormaTransmissao = "Picada de fêmea do mosquito Aedes infectada. Não há transmissão direta entre pessoas.",
        OrgaosSistemasAfetados = "Sistema vascular, fígado; em casos graves pode afetar múltiplos órgãos.",
        MetodosDiagnostico = "Avaliação clínico-epidemiológica; confirmação laboratorial por detecção do antígeno NS1, sorologia (IgM/IgG) ou RT-PCR.",
        Tratamento = "Sem antiviral específico. Tratamento sintomático: hidratação, controle da febre e da dor (evitando ácido acetilsalicílico e anti-inflamatórios não esteroidais, que aumentam risco de sangramento). Casos graves exigem monitoramento hospitalar.",
        Prevencao = "Eliminação de criadouros do mosquito (água parada), uso de repelentes, telas e roupas protetoras; vacinas contra dengue existem e são recomendadas para grupos e faixas etárias específicas conforme diretrizes locais.",
        Complicacoes = "Dengue grave (antigamente chamada febre hemorrágica da dengue): extravasamento de plasma, sangramentos, choque e comprometimento de órgãos.",
        Prognostico = "Bom na maioria dos casos, com recuperação em cerca de uma a duas semanas. Dengue grave é uma emergência médica que pode ser fatal se não tratada a tempo.",
        Gravidade = Severity.Variavel,
        Transmissibilidade = Transmissibility.Alta,
        RiscoComplicacoes = ComplicationRisk.Moderado,
        Mortalidade = MortalityLevel.VariavelConformeContexto,
        Curabilidade = Curability.SemTratamentoEspecifico,
        Prevenibilidade = Preventability.ParcialmentePrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelEAcessivel,
        NotaIndicadores = "A maioria dos casos é leve e autolimitada; a gravidade e o risco de complicações sobem bastante em reinfecções por sorotipo diferente e dependem de diagnóstico e manejo precoces.",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["viral"]],
        Sintomas =
        [
            Sintoma("Febre alta de início súbito", "Muito comum"),
            Sintoma("Dor de cabeça intensa", "Muito comum"),
            Sintoma("Dor atrás dos olhos", "Comum"),
            Sintoma("Dores musculares e articulares", "Muito comum"),
            Sintoma("Manchas vermelhas na pele (exantema)", "Comum"),
            Sintoma("Náusea e vômito", "Comum"),
            Sintoma("Dor abdominal intensa (sinal de alarme)", "Ocasional"),
        ],
        Referencias =
        [
            Referencia("Dengue and severe dengue — Fact sheet", "OMS/WHO", "https://www.who.int/news-room/fact-sheets/detail/dengue-and-severe-dengue"),
            Referencia("Dengue", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/d/dengue"),
            Referencia("Dengue — About Dengue", "CDC", "https://www.cdc.gov/dengue/index.html"),
        ],
    };

    // ────────────────────────────────────────────────────────────────
    // 2. Tuberculose — bacteriana
    // ────────────────────────────────────────────────────────────────
    private static Disease Tuberculose(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Tuberculose",
        NomeCientifico = "Tuberculose (Mycobacterium tuberculosis)",
        OutrosNomes = "TB; antigamente \"tísica\"",
        Especialidade = "Pneumologia / Infectologia",
        DescricaoResumida = "Doença infecciosa bacteriana crônica que afeta principalmente os pulmões, transmitida pelo ar. É curável na grande maioria dos casos com tratamento completo e correto.",
        Origem = "Causada pelo bacilo Mycobacterium tuberculosis (bacilo de Koch), conhecido desde a Antiguidade e ainda uma das principais causas de morte por doença infecciosa no mundo.",
        Causa = "Infecção pela bactéria Mycobacterium tuberculosis.",
        AgenteCausador = "Mycobacterium tuberculosis (bacilo de Koch).",
        FatoresDeRisco = "Contato próximo e prolongado com pessoa com TB pulmonar ativa, imunossupressão (incluindo HIV), desnutrição, tabagismo, ambientes fechados e com pouca ventilação, populações privadas de liberdade.",
        FormaTransmissao = "Via aérea: gotículas respiratórias expelidas por pessoa com tuberculose pulmonar ativa ao tossir, espirrar ou falar.",
        OrgaosSistemasAfetados = "Principalmente pulmões (forma pulmonar); pode acometer outros órgãos (forma extrapulmonar), como gânglios, ossos e meninges.",
        MetodosDiagnostico = "Baciloscopia de escarro, teste rápido molecular (ex.: GeneXpert MTB/RIF), cultura para micobactérias, radiografia de tórax, prova tuberculínica (PPD) para infecção latente.",
        Tratamento = "Esquema padrão com combinação de antibióticos (rifampicina, isoniazida, pirazinamida e etambutol) por cerca de 6 meses, sob supervisão; interromper o tratamento antes do tempo favorece resistência bacteriana.",
        Prevencao = "Vacina BCG (protege principalmente formas graves em crianças), diagnóstico e tratamento precoces de casos ativos, ventilação adequada de ambientes, tratamento da infecção latente em grupos de risco.",
        Complicacoes = "Destruição de tecido pulmonar, disseminação para outros órgãos (TB extrapulmonar/miliar), resistência a múltiplos medicamentos (TB multirresistente) quando o tratamento é incompleto ou inadequado.",
        Prognostico = "Excelente quando tratada corretamente até o fim — a maioria dos pacientes se cura. Sem tratamento, pode ser fatal.",
        Gravidade = Severity.Moderada,
        Transmissibilidade = Transmissibility.Alta,
        RiscoComplicacoes = ComplicationRisk.Moderado,
        Mortalidade = MortalityLevel.VariavelConformeContexto,
        Curabilidade = Curability.Curavel,
        Prevenibilidade = Preventability.ParcialmentePrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelEAcessivel,
        NotaIndicadores = "Curável na quase totalidade dos casos com tratamento completo; a letalidade sobe consideravelmente quando o diagnóstico é tardio, o tratamento é incompleto ou há resistência a medicamentos.",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["bacteriana"], cat["respiratoria"]],
        Sintomas =
        [
            Sintoma("Tosse persistente (mais de 2–3 semanas)", "Muito comum"),
            Sintoma("Tosse com sangue (hemoptise)", "Ocasional"),
            Sintoma("Febre baixa vespertina", "Comum"),
            Sintoma("Sudorese noturna", "Comum"),
            Sintoma("Perda de peso", "Comum"),
            Sintoma("Fadiga", "Comum"),
        ],
        Referencias =
        [
            Referencia("Tuberculosis — Fact sheet", "OMS/WHO", "https://www.who.int/news-room/fact-sheets/detail/tuberculosis"),
            Referencia("Tuberculose", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/t/tuberculose"),
            Referencia("Tuberculosis (TB)", "CDC", "https://www.cdc.gov/tb/index.html"),
        ],
    };

    // ────────────────────────────────────────────────────────────────
    // 3. Candidíase — fúngica
    // ────────────────────────────────────────────────────────────────
    private static Disease Candidiase(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Candidíase",
        NomeCientifico = "Candidíase (Candida spp., principalmente C. albicans)",
        OutrosNomes = "Monilíase; \"sapinho\" (forma oral)",
        Especialidade = "Infectologia / Dermatologia / Ginecologia",
        DescricaoResumida = "Infecção causada por fungos do gênero Candida, que normalmente vivem em equilíbrio no corpo humano e podem se proliferar em excesso em determinadas condições, afetando pele, mucosas orais, genitais ou, mais raramente, a corrente sanguínea.",
        Origem = "Candida albicans e outras espécies do gênero fazem parte da microbiota normal da pele, boca, trato digestivo e vagina; a doença surge quando esse equilíbrio é rompido.",
        Causa = "Crescimento excessivo de fungos do gênero Candida, favorecido por uso de antibióticos, imunossupressão, diabetes descontrolado, umidade e calor local, entre outros fatores.",
        AgenteCausador = "Fungos do gênero Candida (mais comumente Candida albicans).",
        FatoresDeRisco = "Uso recente de antibióticos, diabetes mellitus, gravidez, imunossupressão (incluindo HIV), uso de corticoides, ambientes úmidos e quentes, higiene inadequada.",
        FormaTransmissao = "Geralmente não é considerada uma infecção transmissível clássica — na maior parte dos casos resulta de desequilíbrio da própria microbiota do indivíduo. Pode haver transmissão em contato íntimo (ex.: candidíase genital) ou de mãe para recém-nascido durante o parto.",
        OrgaosSistemasAfetados = "Pele, mucosa oral, mucosa genital; em pacientes gravemente imunossuprimidos pode se tornar sistêmica (candidemia).",
        MetodosDiagnostico = "Exame clínico, exame microscópico direto de raspado ou secreção, cultura fúngica; em casos sistêmicos, hemocultura.",
        Tratamento = "Antifúngicos tópicos (cremes, óvulos) ou orais (ex.: fluconazol), conforme localização e gravidade.",
        Prevencao = "Controle de fatores de risco (ex.: glicemia em diabéticos), evitar umidade prolongada, uso racional de antibióticos, higiene adequada.",
        Complicacoes = "Recorrência frequente; em imunossuprimidos graves, pode evoluir para candidíase invasiva/sistêmica, uma condição potencialmente grave.",
        Prognostico = "Excelente nas formas superficiais, com boa resposta ao tratamento. A forma sistêmica é mais séria e depende do estado imunológico do paciente.",
        Gravidade = Severity.Leve,
        Transmissibilidade = Transmissibility.Baixa,
        RiscoComplicacoes = ComplicationRisk.Baixo,
        Mortalidade = MortalityLevel.Baixa,
        Curabilidade = Curability.Curavel,
        Prevenibilidade = Preventability.ParcialmentePrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelEAcessivel,
        NotaIndicadores = "Indicadores referem-se às formas superficiais (mucocutâneas), muito mais comuns. A candidíase invasiva em pacientes imunossuprimidos é bem mais grave e não está refletida nesta classificação geral.",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["fungica"], cat["dermatologica"]],
        Sintomas =
        [
            Sintoma("Coceira (prurido) local", "Muito comum"),
            Sintoma("Ardor", "Comum"),
            Sintoma("Corrimento esbranquiçado", "Comum"),
            Sintoma("Placas brancas na boca", "Ocasional"),
            Sintoma("Vermelhidão local", "Comum"),
        ],
        Referencias =
        [
            Referencia("Candidiasis", "CDC", "https://www.cdc.gov/fungal/diseases/candidiasis/index.html"),
            Referencia("Candidíase", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/c/candidiase"),
        ],
    };

    // ────────────────────────────────────────────────────────────────
    // 4. Malária — parasitária
    // ────────────────────────────────────────────────────────────────
    private static Disease Malaria(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Malária",
        NomeCientifico = "Malária (Plasmodium spp.)",
        OutrosNomes = "Impaludismo; \"febre terçã\"/\"febre quartã\" (conforme a espécie)",
        Especialidade = "Infectologia",
        DescricaoResumida = "Doença parasitária febril transmitida pela picada de mosquitos Anopheles infectados, comum em regiões tropicais. Pode ser grave e fatal, especialmente quando causada por Plasmodium falciparum e sem tratamento oportuno.",
        Origem = "Causada por protozoários do gênero Plasmodium; historicamente uma das doenças infecciosas mais associadas à mortalidade humana em regiões tropicais.",
        Causa = "Infecção por parasitas do gênero Plasmodium (P. falciparum, P. vivax, P. malariae, P. ovale, P. knowlesi).",
        AgenteCausador = "Parasitas do gênero Plasmodium, transmitidos pela fêmea do mosquito Anopheles.",
        FatoresDeRisco = "Viver ou viajar para áreas endêmicas, ausência de imunidade prévia, gravidez, crianças pequenas, não uso de medidas de proteção contra picadas.",
        FormaTransmissao = "Picada da fêmea do mosquito Anopheles infectada. Também pode ocorrer, mais raramente, por transfusão de sangue ou de mãe para filho durante a gestação/parto.",
        OrgaosSistemasAfetados = "Sangue (hemácias), fígado; em casos graves pode afetar cérebro (malária cerebral), rins e outros órgãos.",
        MetodosDiagnostico = "Exame de gota espessa e esfregaço sanguíneo ao microscópio, testes rápidos antigênicos, PCR.",
        Tratamento = "Antimaláricos específicos conforme a espécie de Plasmodium e a gravidade, como esquemas à base de derivados de artemisinina; casos graves exigem tratamento hospitalar e, muitas vezes, medicação intravenosa.",
        Prevencao = "Uso de mosquiteiros tratados com inseticida, repelentes, telas em janelas, medicação profilática para viajantes a áreas de risco; não existe vacina de uso amplamente disseminado equivalente às de outras doenças, embora vacinas contra malária já estejam em uso em alguns países.",
        Complicacoes = "Malária grave (anemia intensa, insuficiência renal, malária cerebral, edema pulmonar), especialmente por P. falciparum.",
        Prognostico = "Bom com diagnóstico e tratamento precoces. Pode ser fatal em poucos dias se a forma grave não for tratada a tempo.",
        Gravidade = Severity.Variavel,
        Transmissibilidade = Transmissibility.Alta,
        RiscoComplicacoes = ComplicationRisk.Alto,
        Mortalidade = MortalityLevel.VariavelConformeContexto,
        Curabilidade = Curability.Curavel,
        Prevenibilidade = Preventability.ParcialmentePrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelComAcessoLimitado,
        NotaIndicadores = "Curável quando tratada precocemente, mas o risco de complicações e óbito sobe rapidamente em infecções por P. falciparum não tratadas ou com acesso tardio a serviços de saúde.",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["parasitaria"]],
        Sintomas =
        [
            Sintoma("Febre alta", "Muito comum"),
            Sintoma("Calafrios", "Muito comum"),
            Sintoma("Sudorese intensa", "Comum"),
            Sintoma("Dor de cabeça", "Comum"),
            Sintoma("Dores musculares", "Comum"),
            Sintoma("Náusea e vômito", "Comum"),
        ],
        Referencias =
        [
            Referencia("Malaria — Fact sheet", "OMS/WHO", "https://www.who.int/news-room/fact-sheets/detail/malaria"),
            Referencia("Malária", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/m/malaria"),
            Referencia("Malaria", "CDC", "https://www.cdc.gov/malaria/index.html"),
        ],
    };

    // ────────────────────────────────────────────────────────────────
    // 5. Diabetes mellitus tipo 1 — autoimune / metabólica
    // ────────────────────────────────────────────────────────────────
    private static Disease DiabetesTipo1(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Diabetes mellitus tipo 1",
        NomeCientifico = "Diabetes mellitus tipo 1",
        OutrosNomes = "Diabetes insulinodependente; diabetes juvenil (termo antigo)",
        Especialidade = "Endocrinologia",
        DescricaoResumida = "Doença crônica autoimune em que o sistema imunológico destroi as células do pâncreas produtoras de insulina, levando à necessidade de reposição de insulina por toda a vida.",
        Origem = "Resulta de destruição autoimune das células beta das ilhotas pancreáticas; costuma se manifestar na infância ou adolescência, mas pode surgir em qualquer idade.",
        Causa = "Destruição autoimune das células beta do pâncreas, com componente genético predisponente e possíveis gatilhos ambientais ainda em estudo.",
        AgenteCausador = null,
        FatoresDeRisco = "Histórico familiar de diabetes tipo 1, presença de autoanticorpos específicos, alguns fatores genéticos (ex.: certos genes HLA).",
        FormaTransmissao = null,
        OrgaosSistemasAfetados = "Pâncreas (células beta); sistema metabólico como um todo — a longo prazo pode afetar olhos, rins, nervos, coração e vasos sanguíneos.",
        MetodosDiagnostico = "Glicemia de jejum, hemoglobina glicada (HbA1c), teste oral de tolerância à glicose, dosagem de autoanticorpos (ex.: anti-GAD, anti-ilhota) e peptídeo C.",
        Tratamento = "Insulinoterapia contínua (múltiplas injeções diárias ou bomba de insulina), monitoramento da glicemia, ajuste de dieta e atividade física.",
        Prevencao = "Não há forma comprovada de prevenção primária até o momento; pesquisas sobre imunoterapia para retardar o início estão em andamento.",
        Complicacoes = "Cetoacidose diabética (aguda e potencialmente grave), hipoglicemia por excesso de insulina, e a longo prazo: retinopatia, nefropatia, neuropatia e doença cardiovascular.",
        Prognostico = "Com tratamento e acompanhamento adequados, a maioria das pessoas leva vida ativa e prolongada; controle glicêmico inadequado aumenta o risco de complicações crônicas.",
        Gravidade = Severity.Moderada,
        Transmissibilidade = Transmissibility.NaoTransmissivel,
        RiscoComplicacoes = ComplicationRisk.Moderado,
        Mortalidade = MortalityLevel.Baixa,
        Curabilidade = Curability.ControlavelComTratamento,
        Prevenibilidade = Preventability.NaoPrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelComAcessoLimitado,
        NotaIndicadores = "Doença crônica sem cura atual: o tratamento controla a condição e reduz drasticamente o risco de complicações, mas exige manejo contínuo por toda a vida. Acesso a insulina e insumos varia bastante entre regiões.",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["autoimune"], cat["metabolica"], cat["endocrina"]],
        Sintomas =
        [
            Sintoma("Sede excessiva (polidipsia)", "Muito comum"),
            Sintoma("Urinar com frequência (poliúria)", "Muito comum"),
            Sintoma("Perda de peso não intencional", "Comum"),
            Sintoma("Fadiga", "Comum"),
            Sintoma("Visão turva", "Ocasional"),
            Sintoma("Fome excessiva (polifagia)", "Comum"),
        ],
        Referencias =
        [
            Referencia("Diabetes — Fact sheet", "OMS/WHO", "https://www.who.int/news-room/fact-sheets/detail/diabetes"),
            Referencia("Diabetes", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/d/diabetes"),
        ],
    };

    // ────────────────────────────────────────────────────────────────
    // 6. Hipertensão arterial — cardiovascular
    // ────────────────────────────────────────────────────────────────
    private static Disease HipertensaoArterial(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Hipertensão arterial",
        NomeCientifico = "Hipertensão arterial sistêmica",
        OutrosNomes = "Pressão alta",
        Especialidade = "Cardiologia",
        DescricaoResumida = "Condição crônica em que a pressão do sangue nas artérias permanece persistentemente elevada, aumentando o risco de doenças cardiovasculares e renais. Frequentemente assintomática, por isso é apelidada de \"assassina silenciosa\".",
        Origem = "Na maioria dos casos (hipertensão primária ou essencial) não há uma causa única identificável, resultando de interação entre genética, dieta, estilo de vida e envelhecimento. Uma parcela menor tem causa secundária identificável (ex.: doença renal, hormonal).",
        Causa = "Multifatorial: predisposição genética, dieta rica em sódio, sedentarismo, obesidade, consumo excessivo de álcool, estresse crônico; em alguns casos, causas secundárias específicas.",
        AgenteCausador = null,
        FatoresDeRisco = "Histórico familiar, idade avançada, obesidade, sedentarismo, dieta rica em sal, consumo excessivo de álcool, tabagismo, estresse crônico.",
        FormaTransmissao = null,
        OrgaosSistemasAfetados = "Sistema cardiovascular (coração e vasos sanguíneos); a longo prazo pode afetar rins, olhos (retina) e cérebro.",
        MetodosDiagnostico = "Aferição repetida da pressão arterial em consulta, monitorização ambulatorial (MAPA) ou residencial (MRPA) da pressão arterial.",
        Tratamento = "Mudanças de estilo de vida (redução de sal, atividade física, controle de peso, redução do álcool) associadas, quando necessário, a medicamentos anti-hipertensivos.",
        Prevencao = "Alimentação com baixo teor de sódio, atividade física regular, manutenção de peso saudável, moderação no consumo de álcool, não fumar, controle do estresse.",
        Complicacoes = "Infarto do miocárdio, acidente vascular cerebral (AVC), insuficiência cardíaca, doença renal crônica, retinopatia hipertensiva.",
        Prognostico = "Bom controle é possível na maioria dos casos com tratamento e mudanças de hábitos; hipertensão não controlada aumenta substancialmente o risco cardiovascular ao longo dos anos.",
        Gravidade = Severity.Variavel,
        Transmissibilidade = Transmissibility.NaoTransmissivel,
        RiscoComplicacoes = ComplicationRisk.Alto,
        Mortalidade = MortalityLevel.VariavelConformeContexto,
        Curabilidade = Curability.ControlavelComTratamento,
        Prevenibilidade = Preventability.ParcialmentePrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelEAcessivel,
        NotaIndicadores = "Costuma ser assintomática por anos, mas é um dos principais fatores de risco cardiovascular do mundo — daí o risco de complicações classificado como alto, mesmo com gravidade percebida baixa no dia a dia.",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["cardiovascular"]],
        Sintomas =
        [
            Sintoma("Geralmente assintomática", "Muito comum"),
            Sintoma("Dor de cabeça (em picos hipertensivos)", "Ocasional"),
            Sintoma("Tontura", "Ocasional"),
            Sintoma("Zumbido", "Raro"),
            Sintoma("Sangramento nasal (em crises)", "Raro"),
        ],
        Referencias =
        [
            Referencia("Hypertension — Fact sheet", "OMS/WHO", "https://www.who.int/news-room/fact-sheets/detail/hypertension"),
            Referencia("Hipertensão", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/h/hipertensao"),
        ],
    };

    // ────────────────────────────────────────────────────────────────
    // 7. Asma — respiratória
    // ────────────────────────────────────────────────────────────────
    private static Disease Asma(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Asma",
        NomeCientifico = "Asma brônquica",
        OutrosNomes = null,
        Especialidade = "Pneumologia / Alergologia",
        DescricaoResumida = "Doença inflamatória crônica das vias aéreas que causa episódios recorrentes de chiado, falta de ar, aperto no peito e tosse, com gravidade variável entre leve e grave.",
        Origem = "Resulta de inflamação crônica das vias aéreas com hiper-responsividade brônquica; combina predisposição genética (atopia) com fatores ambientais desencadeantes.",
        Causa = "Inflamação crônica das vias respiratórias, com componente genético (atopia/alergias) e gatilhos ambientais (alérgenos, poluição, infecções respiratórias, exercício, ar frio).",
        AgenteCausador = null,
        FatoresDeRisco = "Histórico familiar de asma ou alergias, exposição a alérgenos (ácaros, mofo, pelos de animais), poluição do ar, tabagismo (inclusive passivo), infecções respiratórias na infância, obesidade.",
        FormaTransmissao = null,
        OrgaosSistemasAfetados = "Vias aéreas (brônquios) e pulmões.",
        MetodosDiagnostico = "Avaliação clínica dos sintomas, espirometria (função pulmonar) com teste de resposta a broncodilatador, avaliação de gatilhos alérgicos quando indicado.",
        Tratamento = "Broncodilatadores de alívio rápido para crises e corticoides inalatórios para controle a longo prazo, ajustados conforme gravidade; controle de gatilhos ambientais.",
        Prevencao = "Não há prevenção primária comprovada, mas o controle de gatilhos ambientais (ácaros, fumaça, mofo) reduz a frequência e a gravidade das crises.",
        Complicacoes = "Crises graves (exacerbações) podem levar a insuficiência respiratória; asma mal controlada impacta sono, atividades físicas e qualidade de vida.",
        Prognostico = "Com tratamento adequado, a maioria das pessoas com asma controla bem os sintomas e leva vida normal; crises graves não tratadas podem ser fatais, embora isso seja incomum com acompanhamento adequado.",
        Gravidade = Severity.Variavel,
        Transmissibilidade = Transmissibility.NaoTransmissivel,
        RiscoComplicacoes = ComplicationRisk.Moderado,
        Mortalidade = MortalityLevel.Baixa,
        Curabilidade = Curability.ControlavelComTratamento,
        Prevenibilidade = Preventability.ParcialmentePrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelEAcessivel,
        NotaIndicadores = "A gravidade varia muito de pessoa para pessoa e ao longo do tempo — por isso é classificada como \"variável\" em vez de um único nível fixo.",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["respiratoria"]],
        Sintomas =
        [
            Sintoma("Chiado no peito (sibilos)", "Muito comum"),
            Sintoma("Falta de ar", "Muito comum"),
            Sintoma("Aperto no peito", "Comum"),
            Sintoma("Tosse, especialmente à noite ou aos esforços", "Comum"),
        ],
        Referencias =
        [
            Referencia("Asthma — Fact sheet", "OMS/WHO", "https://www.who.int/news-room/fact-sheets/detail/asthma"),
            Referencia("Asma", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/a/asma"),
        ],
    };

    // ────────────────────────────────────────────────────────────────
    // 8. Anemia falciforme — genética
    // ────────────────────────────────────────────────────────────────
    private static Disease AnemiaFalciforme(Dictionary<string, DiseaseCategory> cat, DateTime agora) => new()
    {
        Nome = "Anemia falciforme",
        NomeCientifico = "Doença falciforme (mutação no gene HBB, hemoglobina S)",
        OutrosNomes = "Drepanocitose",
        Especialidade = "Hematologia",
        DescricaoResumida = "Doença genética hereditária que altera o formato das hemácias, deixando-as em formato de foice. Essas células têm vida mais curta e podem obstruir vasos sanguíneos, causando dor e lesão de órgãos.",
        Origem = "Causada por uma mutação no gene da beta-globina (HBB), que produz a hemoglobina S; é mais frequente em populações com ancestralidade africana, mas ocorre em diversos grupos.",
        Causa = "Mutação genética herdada (autossômica recessiva) que altera a estrutura da hemoglobina.",
        AgenteCausador = null,
        FatoresDeRisco = "Herdar o gene alterado de ambos os pais (forma da doença); ter apenas uma cópia resulta no chamado \"traço falciforme\", geralmente sem sintomas relevantes.",
        FormaTransmissao = "Não transmissível de pessoa para pessoa — é uma condição genética hereditária, transmitida dos pais para os filhos.",
        OrgaosSistemasAfetados = "Sangue e sistema circulatório de forma geral; pode afetar baço, ossos, pulmões, rins e outros órgãos devido à obstrução de pequenos vasos.",
        MetodosDiagnostico = "Eletroforese de hemoglobina, triagem neonatal (teste do pezinho), estudos genéticos complementares quando indicado.",
        Tratamento = "Acompanhamento contínuo, manejo das crises de dor, uso de hidroxiureia para reduzir frequência de crises, transfusões sanguíneas quando indicadas; em casos selecionados, transplante de células-tronco hematopoiéticas.",
        Prevencao = "Não é prevenível no sentido de evitar a mutação; aconselhamento genético e triagem neonatal ajudam no diagnóstico precoce e manejo preventivo de complicações.",
        Complicacoes = "Crises de dor (vaso-oclusivas), anemia crônica, maior suscetibilidade a infecções, síndrome torácica aguda, acidente vascular cerebral, lesão progressiva de órgãos.",
        Prognostico = "Varia conforme acesso a acompanhamento médico contínuo; com cuidado adequado, a expectativa e qualidade de vida melhoraram significativamente nas últimas décadas. O transplante de medula pode ser curativo em casos selecionados.",
        Gravidade = Severity.Grave,
        Transmissibilidade = Transmissibility.NaoTransmissivel,
        RiscoComplicacoes = ComplicationRisk.Alto,
        Mortalidade = MortalityLevel.VariavelConformeContexto,
        Curabilidade = Curability.TratavelSemCuraDefinitiva,
        Prevenibilidade = Preventability.NaoPrevenivel,
        DisponibilidadeTratamento = TreatmentAvailability.DisponivelComAcessoLimitado,
        NotaIndicadores = "O transplante de células-tronco hematopoiéticas pode ser curativo em casos selecionados, mas não é a realidade da maioria dos pacientes — por isso a classificação de curabilidade considera o tratamento padrão (controle contínuo, sem cura definitiva na prática usual).",
        IsFavorito = false,
        CriadoEm = agora,
        AtualizadoEm = agora,
        Categorias = [cat["genetica"], cat["hematologica"]],
        Sintomas =
        [
            Sintoma("Crises de dor (episódios vaso-oclusivos)", "Muito comum"),
            Sintoma("Fadiga por anemia crônica", "Muito comum"),
            Sintoma("Icterícia (pele/olhos amarelados)", "Comum"),
            Sintoma("Inchaço em mãos e pés (em crianças)", "Ocasional"),
            Sintoma("Infecções frequentes", "Comum"),
        ],
        Referencias =
        [
            Referencia("Sickle cell disease — Fact sheet", "OMS/WHO", "https://www.who.int/news-room/fact-sheets/detail/sickle-cell-disease"),
            Referencia("Anemia falciforme", "Ministério da Saúde (Brasil)", "https://www.gov.br/saude/pt-br/assuntos/saude-de-a-a-z/a/anemia-falciforme"),
            Referencia("Sickle Cell Disease", "CDC", "https://www.cdc.gov/ncbddd/sicklecell/index.html"),
        ],
    };
}
