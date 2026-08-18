using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthAtlas.Api.Data;
using HealthAtlas.Api.DTOs;
using HealthAtlas.Api.Models;

namespace HealthAtlas.Api.Controllers;

/// <summary>
/// Coleções ("playlists" de doenças) — ex: "Doenças para prova de Microbiologia".
/// Sem autenticação no MVP: assim como os favoritos, coleções são globais ao
/// app (mesmo modelo de usuário único do Rogues Gallery original).
/// </summary>
[ApiController]
[Route("api/collection")]
public class CollectionController(AppDbContext db) : ControllerBase
{
    // ──────────────────────────────────────────────────────────
    // GET /api/collection
    // ──────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CollectionDto>>> Listar()
    {
        var colecoes = await CarregarQuery().OrderBy(c => c.Nome).ToListAsync();
        return Ok(colecoes.Select(ParaDto));
    }

    // ──────────────────────────────────────────────────────────
    // GET /api/collection/{id}
    // ──────────────────────────────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CollectionDto>> Obter(int id)
    {
        var colecao = await CarregarQuery().FirstOrDefaultAsync(c => c.Id == id);
        return colecao is null ? NotFound() : Ok(ParaDto(colecao));
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/collection
    // ──────────────────────────────────────────────────────────
    [HttpPost]
    public async Task<ActionResult<CollectionDto>> Criar(CollectionFormDto dto)
    {
        var colecao = new Collection
        {
            Nome         = dto.Nome,
            Descricao    = dto.Descricao,
            CriadoEm     = DateTime.UtcNow,
            AtualizadoEm = DateTime.UtcNow,
        };
        db.Collections.Add(colecao);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Obter), new { id = colecao.Id }, ParaDto(colecao));
    }

    // ──────────────────────────────────────────────────────────
    // PUT /api/collection/{id}
    // ──────────────────────────────────────────────────────────
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CollectionDto>> Atualizar(int id, CollectionFormDto dto)
    {
        var colecao = await CarregarQuery().FirstOrDefaultAsync(c => c.Id == id);
        if (colecao is null) return NotFound();

        colecao.Nome         = dto.Nome;
        colecao.Descricao    = dto.Descricao;
        colecao.AtualizadoEm = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ParaDto(colecao));
    }

    // ──────────────────────────────────────────────────────────
    // DELETE /api/collection/{id}
    // ──────────────────────────────────────────────────────────
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Excluir(int id)
    {
        var colecao = await db.Collections.FindAsync(id);
        if (colecao is null) return NotFound();

        db.Collections.Remove(colecao);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ──────────────────────────────────────────────────────────
    // PATCH /api/collection/{id}/favorite  — toggle coleção favorita
    // ──────────────────────────────────────────────────────────
    [HttpPatch("{id:int}/favorite")]
    public async Task<ActionResult<CollectionDto>> ToggleFavorita(int id)
    {
        var colecao = await CarregarQuery().FirstOrDefaultAsync(c => c.Id == id);
        if (colecao is null) return NotFound();

        colecao.IsFavorita  = !colecao.IsFavorita;
        colecao.AtualizadoEm = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ParaDto(colecao));
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/collection/{id}/diseases/{diseaseId}  — adiciona doença
    // ──────────────────────────────────────────────────────────
    [HttpPost("{id:int}/diseases/{diseaseId:int}")]
    public async Task<ActionResult<CollectionDto>> AdicionarDoenca(int id, int diseaseId)
    {
        var colecao = await db.Collections.FindAsync(id);
        if (colecao is null) return NotFound();

        var doencaExiste = await db.Diseases.AnyAsync(d => d.Id == diseaseId);
        if (!doencaExiste) return NotFound(new { mensagem = "Doença não encontrada." });

        var jaExiste = await db.CollectionDiseases.AnyAsync(ci => ci.CollectionId == id && ci.DiseaseId == diseaseId);
        if (!jaExiste)
        {
            db.CollectionDiseases.Add(new CollectionDisease
            {
                CollectionId = id,
                DiseaseId    = diseaseId,
                AdicionadoEm = DateTime.UtcNow,
            });
            colecao.AtualizadoEm = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }

        var atualizada = await CarregarQuery().FirstAsync(c => c.Id == id);
        return Ok(ParaDto(atualizada));
    }

    // ──────────────────────────────────────────────────────────
    // DELETE /api/collection/{id}/diseases/{diseaseId}  — remove doença
    // ──────────────────────────────────────────────────────────
    [HttpDelete("{id:int}/diseases/{diseaseId:int}")]
    public async Task<ActionResult<CollectionDto>> RemoverDoenca(int id, int diseaseId)
    {
        var item = await db.CollectionDiseases.FirstOrDefaultAsync(ci => ci.CollectionId == id && ci.DiseaseId == diseaseId);
        if (item is null) return NotFound();

        db.CollectionDiseases.Remove(item);
        await db.SaveChangesAsync();

        var atualizada = await CarregarQuery().FirstOrDefaultAsync(c => c.Id == id);
        return atualizada is null ? NotFound() : Ok(ParaDto(atualizada));
    }

    // ──────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────
    private IQueryable<Collection> CarregarQuery() =>
        db.Collections
            .Include(c => c.Items).ThenInclude(i => i.Disease).ThenInclude(d => d.Categorias);

    private static CollectionDto ParaDto(Collection c) => new(
        c.Id, c.Nome, c.Descricao, c.IsFavorita, c.CriadoEm, c.AtualizadoEm,
        c.Items
            .OrderBy(i => i.AdicionadoEm)
            .Select(i => new DiseaseSummaryDto(
                i.Disease.Id, i.Disease.Nome, i.Disease.NomeCientifico, i.Disease.DescricaoResumida,
                i.Disease.ImagemPrincipalUrl, i.Disease.IsFavorito,
                i.Disease.Categorias.Select(cat => new DiseaseCategoryDto(cat.Id, cat.Nome, cat.Slug)).ToList(),
                i.Disease.Gravidade, i.Disease.Transmissibilidade))
            .ToList()
    );
}
