using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

/// <summary>
/// Applique les migrations EF Core puis, si la base est vide, insère des ventes de démonstration réparties sur les
/// six derniers mois (elles référencent les clients, ordinateurs et vendeurs de démonstration des autres services).
/// </summary>
public class SalesDbInitializer(SalesDbContext context, TimeProvider horloge, ILogger<SalesDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        // Crée la base si elle n'existe pas et la met au niveau de la dernière migration.
        await context.Database.MigrateAsync();
        await InsererDonneesDeDemonstrationAsync();
    }

    public async Task InsererDonneesDeDemonstrationAsync()
    {
        if (await context.Ventes.AnyAsync())
        {
            logger.LogInformation("Ventes déjà initialisées, aucune donnée ajoutée");
            return;
        }

        var ventes = CreerVentesDeDemonstration(horloge.GetUtcNow().UtcDateTime);
        context.Ventes.AddRange(ventes);
        await context.SaveChangesAsync();

        logger.LogInformation("Base ventes initialisée avec {Nombre} ventes", ventes.Count);
    }

    // Historique fictif : le stock du catalogue de démonstration n'est volontairement pas décrémenté.
    private static List<Vente> CreerVentesDeDemonstration(DateTime maintenant) =>
    [
        Creer(maintenant.AddDays(-170), clientId: 1, utilisateurId: 2, ordinateurId: 4, "OptiPlex 7010", 899m, quantite: 3),
        Creer(maintenant.AddDays(-150), clientId: 2, utilisateurId: 3, ordinateurId: 3, "ThinkPad T14", 1290m),
        Creer(maintenant.AddDays(-120), clientId: 3, utilisateurId: 2, ordinateurId: 1, "ROG Strix G16", 1499m),
        Creer(maintenant.AddDays(-95), clientId: 4, utilisateurId: 4, ordinateurId: 2, "MacBook Pro 14", 2399m),
        Creer(maintenant.AddDays(-80), clientId: 5, utilisateurId: 5, ordinateurId: 4, "OptiPlex 7010", 899m, quantite: 2),
        Creer(maintenant.AddDays(-62), clientId: 1, utilisateurId: 3, ordinateurId: 3, "ThinkPad T14", 1290m, quantite: 2),
        Creer(maintenant.AddDays(-45), clientId: 6, utilisateurId: 2, ordinateurId: 5, "iMac 24", 1599m),
        Creer(maintenant.AddDays(-30), clientId: 2, utilisateurId: 4, ordinateurId: 1, "ROG Strix G16", 1499m),
        Creer(maintenant.AddDays(-12), clientId: 3, utilisateurId: 5, ordinateurId: 4, "OptiPlex 7010", 899m),
        Creer(maintenant.AddDays(-5), clientId: 4, utilisateurId: 2, ordinateurId: 3, "ThinkPad T14", 1290m),
        Creer(maintenant.AddDays(-1), clientId: 5, utilisateurId: 3, ordinateurId: 2, "MacBook Pro 14", 2399m)
    ];

    private static Vente Creer(DateTime date, int clientId, int utilisateurId, int ordinateurId, string nomOrdinateur,
        decimal prixUnitaire, int quantite = 1) => new()
    {
        DateVente = date,
        ClientId = clientId,
        UtilisateurId = utilisateurId,
        OrdinateurId = ordinateurId,
        NomOrdinateur = nomOrdinateur,
        PrixUnitaire = prixUnitaire,
        Quantite = quantite,
        Montant = prixUnitaire * quantite
    };
}
