using HelmuthsCerealApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HelmuthsCerealApp.Data;

public sealed class CerealDbContext : DbContext
{
    public CerealDbContext(DbContextOptions<CerealDbContext> options) : base(options)
    {

    }

    public DbSet<Cereal> Cereals => Set<Cereal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Cereal>();

        entity.ToTable("cereal", "public");
        entity.HasKey(cereal => cereal.Id);

        entity.Property(cereal => cereal.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        entity.HasIndex(cereal => cereal.Name)
            .IsUnique()
            .HasDatabaseName("uq_cereal_name");

        entity.Property(cereal => cereal.Name).HasColumnName("name");
        entity.Property(cereal => cereal.Mfr).HasColumnName("mfr");
        entity.Property(cereal => cereal.Type).HasColumnName("type");
        entity.Property(cereal => cereal.Calories).HasColumnName("calories");
        entity.Property(cereal => cereal.Protein).HasColumnName("protein");
        entity.Property(cereal => cereal.Fat).HasColumnName("fat");
        entity.Property(cereal => cereal.Sodium).HasColumnName("sodium");
        entity.Property(cereal => cereal.Fiber).HasColumnName("fiber");
        entity.Property(cereal => cereal.Carbo).HasColumnName("carbo");
        entity.Property(cereal => cereal.Sugars).HasColumnName("sugars");
        entity.Property(cereal => cereal.Potass).HasColumnName("potass");
        entity.Property(cereal => cereal.Vitamins).HasColumnName("vitamins");
        entity.Property(cereal => cereal.Shelf).HasColumnName("shelf");
        entity.Property(cereal => cereal.Weight).HasColumnName("weight");
        entity.Property(cereal => cereal.Cups).HasColumnName("cups");
        entity.Property(cereal => cereal.Rating).HasColumnName("rating");
    }
}
