using Microsoft.EntityFrameworkCore;
using RoguesGallery.Api.Models;

namespace RoguesGallery.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Vilao> Viloes => Set<Vilao>();
    public DbSet<SuperPoder> SuperPoderes => Set<SuperPoder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vilao>(e =>
        {
            e.HasKey(v => v.Id);
            e.Property(v => v.NomeVilao).IsRequired();
            e.HasMany(v => v.Poderes)
             .WithOne(p => p.Vilao)
             .HasForeignKey(p => p.VilaoId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SuperPoder>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Nome).IsRequired();
        });
    }
}
