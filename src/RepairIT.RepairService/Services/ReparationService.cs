using RepairIT.RepairService.Repositories;
using RepairIT.RepairService.ServicesExternes;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;
using RepairIT.Shared.Regles;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Services;

public class ReparationService(
    IReparationRepository reparations,
    ITypeReparationRepository typesReparation,
    IVerificateurReferences verificateurReferences,
    TimeProvider horloge,
    ILogger<ReparationService> logger) : IReparationService
{
    private DateTime Maintenant => horloge.GetUtcNow().UtcDateTime;

    public async Task<IReadOnlyList<Reparation>> ListerAsync(FiltreReparations filtre) => await reparations.ListerAsync(filtre);

    public Task<Reparation?> ObtenirParIdAsync(int id) => reparations.TrouverParIdAsync(id);

    public async Task<ResultatOperation<Reparation>> EnregistrerAsync(EnregistrerReparationRequest requete)
    {
        var typeReparation = await typesReparation.TrouverParIdAsync(requete.TypeReparationId);
        if (typeReparation is null)
        {
            return EnregistrementRefuse($"Type de réparation {requete.TypeReparationId} introuvable.");
        }

        var referenceInvalide = await verificateurReferences.TrouverReferenceInvalideAsync(
            requete.ClientId, requete.OrdinateurId, requete.UtilisateurId);
        if (referenceInvalide is not null)
        {
            return EnregistrementRefuse(referenceInvalide);
        }

        var reparation = new Reparation
        {
            ClientId = requete.ClientId,
            OrdinateurId = requete.OrdinateurId,
            UtilisateurId = requete.UtilisateurId,
            TypeReparation = typeReparation,
            Description = requete.Description?.Trim() ?? string.Empty,
            Montant = requete.Montant ?? typeReparation.TarifIndicatif,
            Statut = StatutReparation.EnAttente,
            DateDepot = Maintenant
        };
        await reparations.AjouterAsync(reparation);

        logger.LogInformation("Réparation {Id} enregistrée ({Type}) pour le client {ClientId}",
            reparation.Id, typeReparation.Libelle, reparation.ClientId);
        return ResultatOperation<Reparation>.Succes(reparation);
    }

    public Task<ResultatOperation<Reparation>> ChangerStatutAsync(int id, StatutReparation nouveauStatut) =>
        ModifierAsync(id, reparation => AppliquerStatut(reparation, nouveauStatut));

    public Task<ResultatOperation<Reparation>> CloturerAsync(int id, decimal? montantFinal) =>
        ModifierAsync(id, reparation =>
        {
            if (CycleDeVieReparation.EstCloture(reparation.Statut))
            {
                return "Cette réparation est déjà clôturée.";
            }

            var refus = AppliquerStatut(reparation, StatutReparation.Termine);
            if (refus is null && montantFinal is not null)
            {
                reparation.Montant = montantFinal.Value;
            }

            return refus;
        });

    public Task<ResultatOperation<Reparation>> ArchiverAsync(int id) => ModifierAsync(id, Archiver);

    /// <summary>
    /// Charge la réparation, lui applique la modification demandée puis sauvegarde.
    /// La modification retourne le motif d'un refus, ou null si les règles métier l'autorisent.
    /// </summary>
    private async Task<ResultatOperation<Reparation>> ModifierAsync(int id, Func<Reparation, string?> modification)
    {
        var reparation = await reparations.TrouverParIdAsync(id);
        if (reparation is null)
        {
            logger.LogWarning("Réparation {Id} introuvable", id);
            return ResultatOperation<Reparation>.Introuvable();
        }

        var refus = reparation.EstArchivee ? "Une réparation archivée ne peut plus être modifiée." : modification(reparation);
        if (refus is not null)
        {
            logger.LogWarning("Modification de la réparation {Id} refusée : {Motif}", id, refus);
            return ResultatOperation<Reparation>.Conflit(refus);
        }

        await reparations.SauvegarderAsync();

        logger.LogInformation("Réparation {Id} mise à jour : statut {Statut}, archivée : {Archivee}",
            id, reparation.Statut, reparation.EstArchivee);
        return ResultatOperation<Reparation>.Succes(reparation);
    }

    private string? AppliquerStatut(Reparation reparation, StatutReparation nouveauStatut)
    {
        if (!CycleDeVieReparation.PeutPasser(reparation.Statut, nouveauStatut))
        {
            return $"Une réparation « {reparation.Statut.Libelle()} » ne peut pas passer à « {nouveauStatut.Libelle()} ».";
        }

        reparation.Statut = nouveauStatut;
        if (CycleDeVieReparation.EstCloture(nouveauStatut))
        {
            // Terminé puis Livré : la date de clôture reste celle de la fin du travail.
            reparation.DateCloture ??= Maintenant;
        }

        return null;
    }

    private string? Archiver(Reparation reparation)
    {
        if (!CycleDeVieReparation.EstFinal(reparation.Statut))
        {
            return "Seule une réparation livrée ou annulée peut être archivée.";
        }

        reparation.DateArchivage = Maintenant;
        return null;
    }

    private ResultatOperation<Reparation> EnregistrementRefuse(string motif)
    {
        logger.LogWarning("Enregistrement de réparation refusé : {Motif}", motif);
        return ResultatOperation<Reparation>.Invalide(motif);
    }
}
