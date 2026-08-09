using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoguesGallery.Api.Data;
using RoguesGallery.Api.DTOs;
using RoguesGallery.Api.Models;
using RoguesGallery.Api.Services;

namespace RoguesGallery.Api.Controllers;

[ApiController]
[Route("api/vilao")]
public class VilaoController(AppDbContext db, MarvelService marvel, ImageService imagens) : ControllerBase
{
    // ──────────────────────────────────────────────────────────
    // GET /api/vilao
    // Query params opcionais: busca, poder, favoritos=true
    // ──────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VilaoDto>>> Listar(
        [FromQuery] string? busca,
        [FromQuery] string? poder,
        [FromQuery] bool?   favoritos)
    {
        var query = db.Viloes.Include(v => v.Poderes).AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(v =>
                v.NomeVilao.Contains(busca) ||
                (v.Nome != null && v.Nome.Contains(busca)));

        if (!string.IsNullOrWhiteSpace(poder))
            query = query.Where(v => v.Poderes.Any(p => p.Nome.Contains(poder)));

        if (favoritos == true)
            query = query.Where(v => v.IsFavorito);

        return Ok((await query.ToListAsync()).Select(ParaDto));
    }

    // ──────────────────────────────────────────────────────────
    // GET /api/vilao/poderes  — lista todos os poderes únicos
    // (rota estática ANTES da rota dinâmica {id})
    // ──────────────────────────────────────────────────────────
    [HttpGet("poderes")]
    public async Task<ActionResult<IEnumerable<string>>> ListarPoderes()
    {
        var poderes = await db.SuperPoderes
            .Select(p => p.Nome)
            .Distinct()
            .OrderBy(p => p)
            .ToListAsync();

        return Ok(poderes);
    }

    // ──────────────────────────────────────────────────────────
    // GET /api/vilao/{id}
    // ──────────────────────────────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VilaoDto>> Obter(int id)
    {
        var vilao = await db.Viloes.Include(v => v.Poderes).FirstOrDefaultAsync(v => v.Id == id);
        return vilao is null ? NotFound() : Ok(ParaDto(vilao));
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/vilao
    // ──────────────────────────────────────────────────────────
    [HttpPost]
    public async Task<ActionResult<VilaoDto>> Criar(VilaoFormDto dto)
    {
        var vilao = DeDto(dto);
        vilao.CriadoEm     = DateTime.UtcNow;
        vilao.AtualizadoEm = DateTime.UtcNow;

        db.Viloes.Add(vilao);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Obter), new { id = vilao.Id }, ParaDto(vilao));
    }

    // ──────────────────────────────────────────────────────────
    // PUT /api/vilao/{id}
    // ──────────────────────────────────────────────────────────
    [HttpPut("{id:int}")]
    public async Task<ActionResult<VilaoDto>> Atualizar(int id, VilaoFormDto dto)
    {
        var vilao = await db.Viloes.Include(v => v.Poderes).FirstOrDefaultAsync(v => v.Id == id);
        if (vilao is null) return NotFound();

        vilao.NomeVilao     = dto.NomeVilao;
        vilao.Nome          = dto.Nome;
        vilao.Idade         = dto.Idade;
        vilao.Ocupacao      = dto.Ocupacao;
        vilao.Formacao      = dto.Formacao;
        vilao.Relacoes      = dto.Relacoes;
        vilao.Curiosidades  = dto.Curiosidades;
        vilao.Equipamentos  = dto.Equipamentos;
        vilao.Fraquezas     = dto.Fraquezas;
        vilao.ImageUrl      = dto.ImageUrl;
        vilao.NomeEmIngles  = dto.NomeEmIngles;
        vilao.AtualizadoEm  = DateTime.UtcNow;

        // Substitui poderes
        vilao.Poderes.Clear();
        vilao.Poderes.AddRange(dto.Poderes.Select(n => new SuperPoder { Nome = n, VilaoId = id }));

        await db.SaveChangesAsync();
        return Ok(ParaDto(vilao));
    }

    // ──────────────────────────────────────────────────────────
    // DELETE /api/vilao/{id}
    // ──────────────────────────────────────────────────────────
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Excluir(int id)
    {
        var vilao = await db.Viloes.FindAsync(id);
        if (vilao is null) return NotFound();

        db.Viloes.Remove(vilao);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ──────────────────────────────────────────────────────────
    // PATCH /api/vilao/{id}/favoritar  — toggle favorito
    // ──────────────────────────────────────────────────────────
    [HttpPatch("{id:int}/favoritar")]
    public async Task<ActionResult<VilaoDto>> ToggleFavorito(int id)
    {
        var vilao = await db.Viloes.Include(v => v.Poderes).FirstOrDefaultAsync(v => v.Id == id);
        if (vilao is null) return NotFound();

        vilao.IsFavorito   = !vilao.IsFavorito;
        vilao.AtualizadoEm = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ParaDto(vilao));
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/vilao/{id}/imagem  — upload de arquivo
    // ──────────────────────────────────────────────────────────
    [HttpPost("{id:int}/imagem")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<VilaoDto>> UploadImagem(int id, IFormFile file)
    {
        var vilao = await db.Viloes.Include(v => v.Poderes).FirstOrDefaultAsync(v => v.Id == id);
        if (vilao is null) return NotFound();

        var (ok, url, erro) = await imagens.SalvarAsync(file, id);
        if (!ok) return BadRequest(new { mensagem = erro });

        vilao.ImageUrl     = url;
        vilao.AtualizadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(ParaDto(vilao));
    }

    // ──────────────────────────────────────────────────────────
    // POST /api/vilao/{id}/imagem/marvel  — busca imagem na Marvel API
    // ──────────────────────────────────────────────────────────
    [HttpPost("{id:int}/imagem/marvel")]
    public async Task<ActionResult<VilaoDto>> BuscarImagemMarvel(int id)
    {
        var vilao = await db.Viloes.Include(v => v.Poderes).FirstOrDefaultAsync(v => v.Id == id);
        if (vilao is null) return NotFound();

        // Usa o nome em inglês se disponível; caso contrário tenta com o nome em português
        var termoBusca = vilao.NomeEmIngles ?? vilao.NomeVilao;
        var url = await marvel.GetCharacterImageAsync(termoBusca);

        if (url is null)
            return NotFound(new { mensagem = $"Personagem '{termoBusca}' não encontrado na Marvel API. Tente definir o nome em inglês." });

        vilao.ImageUrl     = url;
        vilao.AtualizadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(ParaDto(vilao));
    }

    // ──────────────────────────────────────────────────────────
    // Helpers de mapeamento
    // ──────────────────────────────────────────────────────────
    private static VilaoDto ParaDto(Vilao v) => new(
        v.Id, v.NomeVilao, v.Nome, v.Idade, v.Ocupacao,
        v.Formacao, v.Relacoes, v.Curiosidades,
        v.Equipamentos, v.Fraquezas, v.ImageUrl, v.NomeEmIngles,
        v.IsFavorito,
        v.Poderes.Select(p => p.Nome).ToList()
    );

    private static Vilao DeDto(VilaoFormDto dto) => new()
    {
        NomeVilao    = dto.NomeVilao,
        Nome         = dto.Nome,
        Idade        = dto.Idade,
        Ocupacao     = dto.Ocupacao,
        Formacao     = dto.Formacao,
        Relacoes     = dto.Relacoes,
        Curiosidades = dto.Curiosidades,
        Equipamentos = dto.Equipamentos,
        Fraquezas    = dto.Fraquezas,
        ImageUrl     = dto.ImageUrl,
        NomeEmIngles = dto.NomeEmIngles,
        Poderes      = dto.Poderes.Select(n => new SuperPoder { Nome = n }).ToList(),
    };
}
