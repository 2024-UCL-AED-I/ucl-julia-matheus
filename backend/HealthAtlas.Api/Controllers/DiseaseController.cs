using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthAtlas.Api.Data;
using HealthAtlas.Api.DTOs;
using HealthAtlas.Api.Models;
using HealthAtlas.Api.Services;

namespace HealthAtlas.Api.Controllers;

[ApiController]
[Route("api/disease")]
public class DiseaseController(AppDbContext db, ImageService imagens) : ControllerBase
{
    // ──────────────────────────────────────────────────────────
    // GET /api/disease
    // Query params opcionais: busca, categoria (slug), sintoma, transmissao, favoritos=true
    //
    // "busca" cobre nome, nome científico, agente causador e sintomas — cobre os
    // casos pedidos no MVP (nome da doença, sintoma, agente causador, palavra-chave)
    // sem precisar de busca semântica.
    // ──────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DiseaseSummaryDto>>> Listar(
        [FromQuery] string? busca,
        [FromQuery] string? categoria,
        [FromQuery] string? sintoma,
        [FromQuery] string? transmissao,
        [FromQuery] bool?   favoritos)
    {
        var query = db.Diseases
            .Include(d => d.Categorias)
            .Include(d => d.Sintomas).ThenInclude(s => s.Symptom)
            .AsQueryable();

        // Usamos EF.Functions.Like em vez de string.Contains: o provider do SQLite
        // traduz Contains para instr(), que é case-sensitive — e isso faria uma
        // busca por "febre" não encontrar sintomas cadastrados como "Febre alta".
        // LIKE no SQLite já é case-insensitive para caracteres ASCII (limitação
        // conhecida: não cobre acentuação — ok para o MVP).
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = $"%{busca}%";
            query = query.Where(d =>
                EF.Functions.Like(d.Nome, termo) ||
                (d.NomeCientifico != null && EF.Functions.Like(d.NomeCientifico, termo)) ||
                (d.OutrosNomes != null && EF.Functions.Like(d.OutrosNomes, termo)) ||
                (d.AgenteCausador != null && EF.Functions.Like(d.AgenteCausador, termo)) ||
                (d.FormaTransmissao != null && EF.Functions.Like(d.FormaTransmissao, termo)) ||
                (d.OrgaosSistemasAfetados != null && EF.Functions.Like(d.OrgaosSistemasAfetados, termo)) ||
                d.Sintomas.Any(s => EF.Functions.Like(s.Symptom.Nome, termo)));
        }

        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(d => d.Categorias.Any(c => c.Slug == categoria));

        if (!string.IsNullOrWhiteSpace(sintoma))
        {
            var termoSintoma = $"%{sintoma}%";
            query = query.Where(d => d.Sintomas.Any(s => EF.Functions.Like(s.Symptom.Nome, termoSintoma)));
        }

        if (!string.IsNullOrWhiteSpace(transmissao))
        {
            var termoTransmissao = $"%{transmissao}%";
            query = query.Where(d => d.FormaTransmissao != null && EF.Functions.Like(d.FormaTransmissao, termoTransmissao));
        }

        if (favoritos == true)
            query = query.Where(d => d.IsFavorito);

        var doencas = await query.OrderBy(d => d.Nome).ToListAsync();
        return Ok(doencas.Select(ParaSummaryDto));
    }

    // ──────────────────────────────────────────────────────────
    // GET /api/disease/categories
    // (rota estática ANTES da rota dinâmica {id})
    // ──────────────────────────────────────────────────────────
    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<DiseaseCategoryDto>>> ListarCategorias()
    {
        var categorias = await db.DiseaseCategories
            .OrderBy(c => c.Nome)
            .Select(c => new DiseaseCategoryDto(c.Id, c.Nome, c.Slug))
            .ToListAsync();

        return Ok(categorias);
    }

    // ──────────────────────────────────────────────────────────
    // GET /api/disease/symptoms — todos os sintomas cadastrados, para autocomplete
    // ──────────────────────────────────────────────────────────
    [HttpGet("symptoms")]
    public async Task<ActionResult<IEnumerable<string>>> ListarSintomas()
    {
        var sintomas = await db.Symptoms
            .Select(s => s.Nome)
            .OrderBy(s => s)
            .ToListAsync();

        return Ok(sintomas);
    }

    // ──────────────────────────────────────────────────────────
    // GET /api/disease/{id}
    // ──────────────────────────────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiseaseDto>> Obter(int id)
    {
        var doenca = await CarregarCompleta(id);
        return doenca is null ? NotFound() : Ok(ParaDto(doenca));
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/disease
    // ──────────────────────────────────────────────────────────
    [HttpPost]
    public async Task<ActionResult<DiseaseDto>> Criar(DiseaseFormDto dto)
    {
        var doenca = new Disease
        {
            Nome                       = dto.Nome,
            DescricaoResumida          = dto.DescricaoResumida,
            CriadoEm                   = DateTime.UtcNow,
            AtualizadoEm               = DateTime.UtcNow,
        };
        await AplicarForm(doenca, dto);

        db.Diseases.Add(doenca);
        await db.SaveChangesAsync();

        var completa = await CarregarCompleta(doenca.Id);
        return CreatedAtAction(nameof(Obter), new { id = doenca.Id }, ParaDto(completa!));
    }

    // ──────────────────────────────────────────────────────────
    // PUT /api/disease/{id}
    // ──────────────────────────────────────────────────────────
    [HttpPut("{id:int}")]
    public async Task<ActionResult<DiseaseDto>> Atualizar(int id, DiseaseFormDto dto)
    {
        var doenca = await CarregarCompleta(id);
        if (doenca is null) return NotFound();

        await AplicarForm(doenca, dto);
        doenca.AtualizadoEm = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ParaDto(doenca));
    }

    // ──────────────────────────────────────────────────────────
    // DELETE /api/disease/{id}
    // ──────────────────────────────────────────────────────────
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Excluir(int id)
    {
        var doenca = await db.Diseases.FindAsync(id);
        if (doenca is null) return NotFound();

        db.Diseases.Remove(doenca);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ──────────────────────────────────────────────────────────
    // PATCH /api/disease/{id}/favorite  — toggle favorito
    // ──────────────────────────────────────────────────────────
    [HttpPatch("{id:int}/favorite")]
    public async Task<ActionResult<DiseaseDto>> ToggleFavorito(int id)
    {
        var doenca = await CarregarCompleta(id);
        if (doenca is null) return NotFound();

        doenca.IsFavorito   = !doenca.IsFavorito;
        doenca.AtualizadoEm = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ParaDto(doenca));
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/disease/{id}/images  — upload de arquivo
    // ──────────────────────────────────────────────────────────
    [HttpPost("{id:int}/images")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<DiseaseImageDto>> UploadImagem(
        int id, IFormFile file, [FromForm] DiseaseImageType tipo = DiseaseImageType.Outra, [FromForm] string? legenda = null)
    {
        var doenca = await db.Diseases.FindAsync(id);
        if (doenca is null) return NotFound();

        var (ok, url, erro) = await imagens.SalvarAsync(file, id);
        if (!ok) return BadRequest(new { mensagem = erro });

        var imagem = new DiseaseImage
        {
            DiseaseId = id,
            Url       = url!,
            Tipo      = tipo,
            Legenda   = legenda,
            CriadoEm  = DateTime.UtcNow,
        };
        db.DiseaseImages.Add(imagem);
        await db.SaveChangesAsync();

        return Ok(new DiseaseImageDto(imagem.Id, imagem.Url, imagem.Tipo, imagem.Legenda, imagem.FonteNome, imagem.FonteUrl));
    }

    // ──────────────────────────────────────────────────────────
    // DELETE /api/disease/{id}/images/{imageId}
    // ──────────────────────────────────────────────────────────
    [HttpDelete("{id:int}/images/{imageId:int}")]
    public async Task<ActionResult> ExcluirImagem(int id, int imageId)
    {
        var imagem = await db.DiseaseImages.FirstOrDefaultAsync(i => i.Id == imageId && i.DiseaseId == id);
        if (imagem is null) return NotFound();

        db.DiseaseImages.Remove(imagem);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/disease/{id}/references
    // ──────────────────────────────────────────────────────────
    [HttpPost("{id:int}/references")]
    public async Task<ActionResult<DiseaseReferenceDto>> AdicionarReferencia(int id, DiseaseReferenceFormDto dto)
    {
        var doenca = await db.Diseases.FindAsync(id);
        if (doenca is null) return NotFound();

        var referencia = new DiseaseReference
        {
            DiseaseId           = id,
            Titulo               = dto.Titulo,
            Instituicao          = dto.Instituicao,
            Url                  = dto.Url,
            DataConsulta         = dto.DataConsulta,
            DataRevisaoConteudo  = dto.DataRevisaoConteudo,
        };
        db.DiseaseReferences.Add(referencia);
        await db.SaveChangesAsync();

        return Ok(new DiseaseReferenceDto(referencia.Id, referencia.Titulo, referencia.Instituicao,
            referencia.Url, referencia.DataConsulta, referencia.DataRevisaoConteudo));
    }

    // ──────────────────────────────────────────────────────────
    // DELETE /api/disease/{id}/references/{refId}
    // ──────────────────────────────────────────────────────────
    [HttpDelete("{id:int}/references/{refId:int}")]
    public async Task<ActionResult> ExcluirReferencia(int id, int refId)
    {
        var referencia = await db.DiseaseReferences.FirstOrDefaultAsync(r => r.Id == refId && r.DiseaseId == id);
        if (referencia is null) return NotFound();

        db.DiseaseReferences.Remove(referencia);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ──────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────
    private Task<Disease?> CarregarCompleta(int id) =>
        db.Diseases
            .Include(d => d.Categorias)
            .Include(d => d.Sintomas).ThenInclude(s => s.Symptom)
            .Include(d => d.Imagens)
            .Include(d => d.Referencias)
            .FirstOrDefaultAsync(d => d.Id == id);

    /// <summary>Aplica os campos de um form (criação ou edição) na entidade, incluindo
    /// a substituição de categorias e sintomas (cria sintomas novos automaticamente).</summary>
    private async Task AplicarForm(Disease doenca, DiseaseFormDto dto)
    {
        doenca.Nome                       = dto.Nome;
        doenca.NomeCientifico             = dto.NomeCientifico;
        doenca.OutrosNomes                = dto.OutrosNomes;
        doenca.Especialidade              = dto.Especialidade;
        doenca.DescricaoResumida          = dto.DescricaoResumida;
        doenca.Origem                     = dto.Origem;
        doenca.Causa                      = dto.Causa;
        doenca.AgenteCausador             = dto.AgenteCausador;
        doenca.FatoresDeRisco             = dto.FatoresDeRisco;
        doenca.FormaTransmissao           = dto.FormaTransmissao;
        doenca.OrgaosSistemasAfetados     = dto.OrgaosSistemasAfetados;
        doenca.MetodosDiagnostico         = dto.MetodosDiagnostico;
        doenca.Tratamento                 = dto.Tratamento;
        doenca.Prevencao                  = dto.Prevencao;
        doenca.Complicacoes               = dto.Complicacoes;
        doenca.Prognostico                = dto.Prognostico;
        doenca.ImagemPrincipalUrl         = dto.ImagemPrincipalUrl;
        doenca.Gravidade                  = dto.Gravidade;
        doenca.Transmissibilidade         = dto.Transmissibilidade;
        doenca.RiscoComplicacoes          = dto.RiscoComplicacoes;
        doenca.Mortalidade                = dto.Mortalidade;
        doenca.Curabilidade               = dto.Curabilidade;
        doenca.Prevenibilidade            = dto.Prevenibilidade;
        doenca.DisponibilidadeTratamento  = dto.DisponibilidadeTratamento;
        doenca.NotaIndicadores            = dto.NotaIndicadores;

        var categorias = await db.DiseaseCategories
            .Where(c => dto.CategoriaIds.Contains(c.Id))
            .ToListAsync();
        doenca.Categorias.Clear();
        doenca.Categorias.AddRange(categorias);

        doenca.Sintomas.Clear();
        foreach (var item in dto.Sintomas)
        {
            var nome = item.Nome.Trim();
            if (nome.Length == 0) continue;

            var symptom = await db.Symptoms.FirstOrDefaultAsync(s => s.Nome == nome)
                ?? new Symptom { Nome = nome };
            if (symptom.Id == 0) db.Symptoms.Add(symptom);

            doenca.Sintomas.Add(new DiseaseSymptom { Symptom = symptom, Frequencia = item.Frequencia });
        }
    }

    private static DiseaseSummaryDto ParaSummaryDto(Disease d) => new(
        d.Id, d.Nome, d.NomeCientifico, d.DescricaoResumida, d.ImagemPrincipalUrl, d.IsFavorito,
        d.Categorias.Select(c => new DiseaseCategoryDto(c.Id, c.Nome, c.Slug)).ToList(),
        d.Gravidade, d.Transmissibilidade
    );

    private static DiseaseDto ParaDto(Disease d) => new(
        d.Id, d.Nome, d.NomeCientifico, d.OutrosNomes, d.Especialidade, d.DescricaoResumida,
        d.Origem, d.Causa, d.AgenteCausador, d.FatoresDeRisco, d.FormaTransmissao,
        d.OrgaosSistemasAfetados, d.MetodosDiagnostico, d.Tratamento, d.Prevencao,
        d.Complicacoes, d.Prognostico, d.ImagemPrincipalUrl, d.IsFavorito,
        d.Categorias.Select(c => new DiseaseCategoryDto(c.Id, c.Nome, c.Slug)).ToList(),
        d.Sintomas.Select(s => new DiseaseSymptomDto(s.SymptomId, s.Symptom.Nome, s.Frequencia)).ToList(),
        d.Imagens.Select(i => new DiseaseImageDto(i.Id, i.Url, i.Tipo, i.Legenda, i.FonteNome, i.FonteUrl)).ToList(),
        d.Referencias.Select(r => new DiseaseReferenceDto(r.Id, r.Titulo, r.Instituicao, r.Url, r.DataConsulta, r.DataRevisaoConteudo)).ToList(),
        new DiseaseIndicatorsDto(d.Gravidade, d.Transmissibilidade, d.RiscoComplicacoes, d.Mortalidade,
            d.Curabilidade, d.Prevenibilidade, d.DisponibilidadeTratamento, d.NotaIndicadores)
    );
}
