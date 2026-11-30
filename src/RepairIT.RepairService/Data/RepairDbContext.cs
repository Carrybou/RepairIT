using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

public class RepairDbContext(DbContextOptions<RepairDbContext> options) : DbContext(options)
{
    public DbSet<Reparation> Reparations => Set<Reparation>();

    public DbSet<TypeReparation> TypesReparation => Set<TypeReparation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var typeReparation = modelBuilder.Entity<TypeReparation>();
        typeReparation.ToTable("TypesReparation");
        typeReparation.Property(t => t.TarifIndicatif).HasPrecision(10, 2);
        typeReparation.HasIndex(t => t.Libelle).IsUnique();

        var reparation = modelBuilder.Entity<Reparation>();
        reparation.ToTable("Reparations");
        reparation.Property(r => r.Statut).HasConversion<string>().HasMaxLength(20);
        reparation.Property(r => r.Montant).HasPrecision(10, 2);
        // Un type déjà utilisé par une réparation ne peut pas être supprimé : l'historique reste cohérent.
        reparation.HasOne(r => r.TypeReparation).WithMany().HasForeignKey(r => r.TypeReparationId).OnDelete(DeleteBehavior.Restrict);
        // Client, ordinateur et utilisateur vivent dans d'autres bases : simples identifiants indexés, sans clé étrangère.
        reparation.HasIndex(r => r.ClientId);
        reparation.HasIndex(r => r.Statut);
    }
}
