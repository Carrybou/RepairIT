using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Tests;

/// <summary>Construit des ventes et des ordinateurs de test en ne précisant que ce qui compte pour chaque test.</summary>
internal static class VenteFabrique
{
    public static Vente Creer(DateTime date, int ordinateurId = 1, decimal prix = 1000m, int quantite = 1,
        int clientId = 1, int utilisateurId = 2, int id = 0) => new()
    {
        Id = id,
        DateVente = DateTime.SpecifyKind(date, DateTimeKind.Utc),
        OrdinateurId = ordinateurId,
        NomOrdinateur = $"PC {ordinateurId}",
        PrixUnitaire = prix,
        Quantite = quantite,
        Montant = prix * quantite,
        ClientId = clientId,
        UtilisateurId = utilisateurId
    };

    public static Ordinateur Ordinateur(int id = 3, decimal prix = 1290m, int stock = 5) => new()
    {
        Id = id,
        Nom = "ThinkPad T14",
        Marque = "Lenovo",
        Processeur = "AMD Ryzen 7",
        RamGo = 32,
        StockageGo = 1024,
        Type = TypeOrdinateur.Portable,
        Prix = prix,
        Stock = stock,
        DateAjout = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc)
    };
}
