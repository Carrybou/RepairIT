using RepairIT.SalesService.Repositories;
using RepairIT.SalesService.ServicesExternes;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.SalesService.Services;

public class VenteService(
    IVenteRepository ventes,
    IReferentielsExternes referentiels,
    TimeProvider horloge,
    ILogger<VenteService> logger) : IVenteService
{
    public async Task<IReadOnlyList<Vente>> ListerAsync(FiltreVentes filtre) => await ventes.ListerAsync(filtre);

    public Task<Vente?> ObtenirParIdAsync(int id) => ventes.TrouverParIdAsync(id);

    public async Task<ResultatOperation<Vente>> EnregistrerAsync(EnregistrerVenteRequest requete)
    {
        // Les appels aux services Clients/Utilisateurs et Catalogue sont lancés ensemble puis attendus.
        var verificationReferences = referentiels.TrouverReferenceInvalideAsync(requete.ClientId, requete.UtilisateurId);
        var consultationOrdinateur = referentiels.ObtenirOrdinateurAsync(requete.OrdinateurId);
        await Task.WhenAll(verificationReferences, consultationOrdinateur);

        var referenceInvalide = await verificationReferences;
        if (referenceInvalide is not null)
        {
            return Refus(ResultatOperation<Vente>.Invalide(referenceInvalide));
        }

        var (ordinateur, erreurCatalogue) = await consultationOrdinateur;
        if (ordinateur is null)
        {
            return Refus(ResultatOperation<Vente>.Invalide(erreurCatalogue ?? $"Ordinateur {requete.OrdinateurId} introuvable."));
        }

        if (ordinateur.Stock < requete.Quantite)
        {
            return Refus(ResultatOperation<Vente>.Conflit(
                $"Stock insuffisant pour « {ordinateur.Nom} » : {ordinateur.Stock} disponible(s), {requete.Quantite} demandé(s)."));
        }

        // Le stock est décrémenté avant l'enregistrement : si le catalogue refuse, aucune vente n'est créée.
        var erreurStock = await referentiels.RetirerDuStockAsync(ordinateur, requete.Quantite);
        if (erreurStock is not null)
        {
            return Refus(ResultatOperation<Vente>.Invalide(erreurStock));
        }

        var vente = new Vente
        {
            DateVente = horloge.GetUtcNow().UtcDateTime,
            ClientId = requete.ClientId,
            UtilisateurId = requete.UtilisateurId,
            OrdinateurId = ordinateur.Id,
            NomOrdinateur = ordinateur.Nom,
            PrixUnitaire = ordinateur.Prix,
            Quantite = requete.Quantite,
            Montant = ordinateur.Prix * requete.Quantite
        };
        await ventes.AjouterAsync(vente);

        logger.LogInformation("Vente {Id} enregistrée : {Quantite} × ordinateur {OrdinateurId} pour le client {ClientId} ({Montant} €)",
            vente.Id, vente.Quantite, vente.OrdinateurId, vente.ClientId, vente.Montant);
        return ResultatOperation<Vente>.Succes(vente);
    }

    private ResultatOperation<Vente> Refus(ResultatOperation<Vente> resultat)
    {
        logger.LogWarning("Vente refusée : {Motif}", resultat.Erreur);
        return resultat;
    }
}
