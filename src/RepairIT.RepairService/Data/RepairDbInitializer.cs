using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

/// <summary>
/// Applique les migrations EF Core puis, si la base est vide, insère les types de réparation du sujet et quelques
/// réparations de démonstration (qui référencent les clients, ordinateurs et utilisateurs de démonstration des autres services).
/// </summary>
public class RepairDbInitializer(RepairDbContext context, ILogger<RepairDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        // Crée la base si elle n'existe pas et la met au niveau de la dernière migration.
        await context.Database.MigrateAsync();
        await InsererDonneesDeDemonstrationAsync();
    }

    public async Task InsererDonneesDeDemonstrationAsync()
    {
        if (await context.TypesReparation.AnyAsync())
        {
            logger.LogInformation("Réparations déjà initialisées, aucune donnée ajoutée");
            return;
        }

        var types = CreerTypesDeReparation();
        context.TypesReparation.AddRange(types);
        var reparations = CreerReparationsDeDemonstration(types.ToDictionary(t => t.Libelle));
        context.Reparations.AddRange(reparations);
        await context.SaveChangesAsync();

        logger.LogInformation("Base réparations initialisée avec {NombreTypes} types et {NombreReparations} réparations",
            types.Count, reparations.Count);
    }

    private static List<TypeReparation> CreerTypesDeReparation() =>
    [
        new() { Libelle = "Diagnostic", TarifIndicatif = 39m },
        new() { Libelle = "Réinstallation Windows", TarifIndicatif = 79m },
        new() { Libelle = "Nettoyage complet", TarifIndicatif = 49m },
        new() { Libelle = "Changement écran", TarifIndicatif = 149m },
        new() { Libelle = "Changement SSD", TarifIndicatif = 119m },
        new() { Libelle = "Changement RAM", TarifIndicatif = 69m },
        new() { Libelle = "Changement batterie", TarifIndicatif = 99m },
        new() { Libelle = "Suppression virus", TarifIndicatif = 59m },
        new() { Libelle = "Récupération de données", TarifIndicatif = 129m }
    ];

    private static List<Reparation> CreerReparationsDeDemonstration(Dictionary<string, TypeReparation> types)
    {
        var maintenant = DateTime.UtcNow;

        return
        [
            Creer(types["Suppression virus"], clientId: 3, ordinateurId: 1, utilisateurId: 4, StatutReparation.EnAttente, depot: maintenant),
            Creer(types["Diagnostic"], clientId: 1, ordinateurId: 2, utilisateurId: 2, StatutReparation.Diagnostic, depot: maintenant.AddDays(-1)),
            Creer(types["Changement SSD"], clientId: 2, ordinateurId: 3, utilisateurId: 3, StatutReparation.EnCours, depot: maintenant.AddDays(-3)),
            Creer(types["Changement batterie"], clientId: 4, ordinateurId: 4, utilisateurId: 2, StatutReparation.Termine,
                depot: maintenant.AddDays(-6), cloture: maintenant.AddDays(-1)),
            Creer(types["Nettoyage complet"], clientId: 5, ordinateurId: 5, utilisateurId: 5, StatutReparation.Livre,
                depot: maintenant.AddDays(-12), cloture: maintenant.AddDays(-8)),
            Creer(types["Récupération de données"], clientId: 6, ordinateurId: 6, utilisateurId: 3, StatutReparation.Annule,
                depot: maintenant.AddDays(-20), cloture: maintenant.AddDays(-18), archivage: maintenant.AddDays(-15))
        ];
    }

    private static Reparation Creer(TypeReparation type, int clientId, int ordinateurId, int utilisateurId,
        StatutReparation statut, DateTime depot, DateTime? cloture = null, DateTime? archivage = null) => new()
    {
        TypeReparation = type,
        ClientId = clientId,
        OrdinateurId = ordinateurId,
        UtilisateurId = utilisateurId,
        Statut = statut,
        Montant = type.TarifIndicatif,
        Description = $"{type.Libelle} demandé au dépôt",
        DateDepot = depot,
        DateCloture = cloture,
        DateArchivage = archivage
    };
}
