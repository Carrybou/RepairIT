using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Data;

/// <summary>Applique les migrations EF Core puis insère des clients de démonstration lorsque la base est vide.</summary>
public class CustomerDbInitializer(CustomerDbContext context, ILogger<CustomerDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        // Crée la base si elle n'existe pas et la met au niveau de la dernière migration.
        await context.Database.MigrateAsync();
        await InsererDonneesDeDemonstrationAsync();
    }

    public async Task InsererDonneesDeDemonstrationAsync()
    {
        if (await context.Clients.AnyAsync())
        {
            logger.LogInformation("Clients déjà initialisés, aucune donnée ajoutée");
            return;
        }

        var clients = CreerClientsDeDemonstration();
        context.Clients.AddRange(clients);
        await context.SaveChangesAsync();

        logger.LogInformation("Base clients initialisée avec {Nombre} clients", clients.Count);
    }

    private static List<Client> CreerClientsDeDemonstration() =>
    [
        Creer("Lefebvre", "Camille", "06 12 34 56 78", "camille.lefebvre@mail.fr", "12 rue de la Paix, 75002 Paris"),
        Creer("Garcia", "Mathis", "07 23 45 67 89", null, "4 avenue Jean Jaurès, 69007 Lyon"),
        Creer("Roux", "Léa", "06 98 76 54 32", "lea.roux@mail.fr", "27 boulevard Victor Hugo, 06000 Nice"),
        Creer("Fournier", "Nathan", "+33 6 45 23 12 90", "nathan.fournier@mail.fr", "8 place du Capitole, 31000 Toulouse"),
        Creer("Girard", "Inès", "07 11 22 33 44", "ines.girard@mail.fr", "56 rue Nationale, 59800 Lille"),
        Creer("Bonnet", "Hugo", "06 55 44 33 22", null, "3 quai des Chartrons, 33000 Bordeaux")
    ];

    private static Client Creer(string nom, string prenom, string telephone, string? email, string adressePostale) => new()
    {
        Nom = nom,
        Prenom = prenom,
        Telephone = telephone,
        Email = email,
        AdressePostale = adressePostale,
        DateCreation = DateTime.UtcNow
    };
}
