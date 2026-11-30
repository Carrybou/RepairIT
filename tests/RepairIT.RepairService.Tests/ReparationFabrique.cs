using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Tests;

/// <summary>Construit des réparations et des types valides pour les tests, en ne précisant que les champs utiles au test.</summary>
internal static class ReparationFabrique
{
    public static readonly DateTime DateDepot = new(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc);

    public static TypeReparation Type(string libelle = "Changement SSD", decimal tarif = 119m, int id = 0) =>
        new() { Id = id, Libelle = libelle, TarifIndicatif = tarif };

    public static Reparation Creer(StatutReparation statut = StatutReparation.EnAttente, int clientId = 1, int id = 0,
        DateTime? dateDepot = null, DateTime? dateArchivage = null, TypeReparation? type = null) => new()
    {
        Id = id,
        Statut = statut,
        ClientId = clientId,
        OrdinateurId = 1,
        UtilisateurId = 1,
        Montant = 100m,
        TypeReparation = type ?? Type(),
        DateDepot = dateDepot ?? DateDepot,
        DateArchivage = dateArchivage
    };
}
