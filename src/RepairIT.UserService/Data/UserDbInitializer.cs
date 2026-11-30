using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;
using RepairIT.UserService.Options;

namespace RepairIT.UserService.Data;

/// <summary>Applique les migrations EF Core puis insère 1 administrateur et 4 gestionnaires lorsque la base est vide.</summary>
public class UserDbInitializer(
    UserDbContext context,
    IOptions<UtilisateurOptions> options,
    ILogger<UserDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        // Crée la base si elle n'existe pas et la met au niveau de la dernière migration.
        await context.Database.MigrateAsync();
        await InsererDonneesDeDemonstrationAsync();
    }

    public async Task InsererDonneesDeDemonstrationAsync()
    {
        if (await context.Utilisateurs.AnyAsync())
        {
            logger.LogInformation("Utilisateurs déjà initialisés, aucune donnée ajoutée");
            return;
        }

        var utilisateurs = CreerUtilisateursDeDemonstration();
        context.Utilisateurs.AddRange(utilisateurs);
        await context.SaveChangesAsync();

        logger.LogInformation("Base utilisateurs initialisée avec {Nombre} comptes", utilisateurs.Count);
    }

    private List<Utilisateur> CreerUtilisateursDeDemonstration() =>
    [
        Creer("Martin", "Alice", "alice.martin@repairit.fr", RoleUtilisateur.Administrateur),
        Creer("Bernard", "Hugo", "hugo.bernard@repairit.fr", RoleUtilisateur.Gestionnaire),
        Creer("Petit", "Chloé", "chloe.petit@repairit.fr", RoleUtilisateur.Gestionnaire),
        Creer("Durand", "Lucas", "lucas.durand@repairit.fr", RoleUtilisateur.Gestionnaire),
        Creer("Moreau", "Emma", "emma.moreau@repairit.fr", RoleUtilisateur.Gestionnaire)
    ];

    private Utilisateur Creer(string nom, string prenom, string email, RoleUtilisateur role) => new()
    {
        Nom = nom,
        Prenom = prenom,
        Email = email,
        Role = role,
        UserKeycloak = options.Value.UserKeycloakParDefaut,
        DateCreation = DateTime.UtcNow
    };
}
