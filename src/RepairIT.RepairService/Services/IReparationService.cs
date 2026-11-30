using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Services;

/// <summary>Règles métier des réparations : enregistrement, suivi du statut, clôture et archivage.</summary>
public interface IReparationService
{
    Task<IReadOnlyList<Reparation>> ListerAsync(FiltreReparations filtre);

    Task<Reparation?> ObtenirParIdAsync(int id);

    /// <summary>Enregistre le dépôt d'un ordinateur (statut « En attente ») après vérification de toutes les références.</summary>
    Task<ResultatOperation<Reparation>> EnregistrerAsync(EnregistrerReparationRequest requete);

    /// <summary>Fait avancer la réparation dans son cycle de vie, si la transition est autorisée.</summary>
    Task<ResultatOperation<Reparation>> ChangerStatutAsync(int id, StatutReparation nouveauStatut);

    /// <summary>Termine la réparation : statut « Terminé », date de clôture et, si fourni, montant final.</summary>
    Task<ResultatOperation<Reparation>> CloturerAsync(int id, decimal? montantFinal);

    /// <summary>Archive une réparation livrée ou annulée : elle n'apparaît plus dans la liste par défaut et devient non modifiable.</summary>
    Task<ResultatOperation<Reparation>> ArchiverAsync(int id);
}
