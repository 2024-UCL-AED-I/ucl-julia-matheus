using Microsoft.EntityFrameworkCore;
using HealthAtlas.Api.Models;

namespace HealthAtlas.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Disease> Diseases => Set<Disease>();
    public DbSet<DiseaseCategory> DiseaseCategories => Set<DiseaseCategory>();
    public DbSet<Symptom> Symptoms => Set<Symptom>();
    public DbSet<DiseaseSymptom> DiseaseSymptoms => Set<DiseaseSymptom>();
    public DbSet<DiseaseImage> DiseaseImages => Set<DiseaseImage>();
    public DbSet<DiseaseReference> DiseaseReferences => Set<DiseaseReference>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<CollectionDisease> CollectionDiseases => Set<CollectionDisease>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Disease>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.Nome).IsRequired();
            e.Property(d => d.DescricaoResumida).IsRequired();

            // Indicadores qualitativos armazenados como texto (não como int) —
            // mantém o banco legível e evita depender da ordem dos enums.
            e.Property(d => d.Gravidade).HasConversion<string>();
            e.Property(d => d.Transmissibilidade).HasConversion<string>();
            e.Property(d => d.RiscoComplicacoes).HasConversion<string>();
            e.Property(d => d.Mortalidade).HasConversion<string>();
            e.Property(d => d.Curabilidade).HasConversion<string>();
            e.Property(d => d.Prevenibilidade).HasConversion<string>();
            e.Property(d => d.DisponibilidadeTratamento).HasConversion<string>();

            // Doença ↔ Categoria: many-to-many implícito (uma doença pode ser, por
            // exemplo, autoimune E metabólica ao mesmo tempo).
            e.HasMany(d => d.Categorias)
             .WithMany(c => c.Diseases)
             .UsingEntity(j => j.ToTable("DiseaseCategoryLink"));
        });

        modelBuilder.Entity<DiseaseCategory>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nome).IsRequired();
            e.Property(c => c.Slug).IsRequired();
            e.HasIndex(c => c.Slug).IsUnique();
        });

        modelBuilder.Entity<Symptom>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Nome).IsRequired();
            e.HasIndex(s => s.Nome).IsUnique();
        });

        modelBuilder.Entity<DiseaseSymptom>(e =>
        {
            e.HasKey(ds => ds.Id);
            e.HasOne(ds => ds.Disease).WithMany(d => d.Sintomas)
             .HasForeignKey(ds => ds.DiseaseId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ds => ds.Symptom).WithMany(s => s.DiseaseSymptoms)
             .HasForeignKey(ds => ds.SymptomId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DiseaseImage>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.Url).IsRequired();
            e.Property(i => i.Tipo).HasConversion<string>();
            e.HasOne(i => i.Disease).WithMany(d => d.Imagens)
             .HasForeignKey(i => i.DiseaseId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DiseaseReference>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Titulo).IsRequired();
            e.HasOne(r => r.Disease).WithMany(d => d.Referencias)
             .HasForeignKey(r => r.DiseaseId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Collection>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nome).IsRequired();
        });

        modelBuilder.Entity<CollectionDisease>(e =>
        {
            e.HasKey(ci => ci.Id);
            e.HasIndex(ci => new { ci.CollectionId, ci.DiseaseId }).IsUnique();
            e.HasOne(ci => ci.Collection).WithMany(c => c.Items)
             .HasForeignKey(ci => ci.CollectionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ci => ci.Disease).WithMany(d => d.ColecoesContendo)
             .HasForeignKey(ci => ci.DiseaseId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
