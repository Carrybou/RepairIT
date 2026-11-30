using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.CustomerService.Tests;

/// <summary>Construit des clients et des requêtes valides pour les tests, en ne précisant que les champs utiles au test.</summary>
internal static class ClientFabrique
{
    public static Client Creer(string nom = "Dupont", string prenom = "Jean", int id = 0) => new()
    {
        Id = id,
        Nom = nom,
        Prenom = prenom,
        Telephone = "06 12 34 56 78",
        Email = "jean.dupont@mail.fr",
        AdressePostale = "1 rue de Paris, 75001 Paris"
    };

    public static ClientRequest Requete(string nom = "Dupont", string? email = "jean.dupont@mail.fr") =>
        new(nom, "Jean", "06 12 34 56 78", email, "1 rue de Paris, 75001 Paris");
}
