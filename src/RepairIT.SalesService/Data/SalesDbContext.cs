using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

public class SalesDbContext(DbContextOptions<SalesDbContext> options) : DbContext(options)
{
    public DbSet<Vente> Ventes => Set<Vente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vente = modelBuilder.Entity<Vente>();
        vente.ToTable("Ventes");
        vente.Property(v => v.PrixUnitaire).HasPrecision(10, 2);
        vente.Property(v => v.Montant).HasPrecision(12, 2);
        vente.Property(v => v.NomOrdinateur).HasMaxLength(100);
        // Client, ordinateur et vendeur vivent dans d'autres bases : simples identifiants indexés, sans clé étrangère.
        // La date est indexée car l'historique et toutes les statistiques filtrent par période.
        vente.HasIndex(v => v.DateVente);
        vente.HasIndex(v => v.ClientId);
        vente.HasIndex(v => v.OrdinateurId);
    }
}
