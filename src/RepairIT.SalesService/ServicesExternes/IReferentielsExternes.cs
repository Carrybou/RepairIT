using RepairIT.Shared.Models;

namespace RepairIT.SalesService.ServicesExternes;

/// <summary>Résultat de la consultation d'un ordinateur : l'ordinateur trouvé, ou le motif de l'échec.</summary>
public record OrdinateurConsulte(Ordinateur? Ordinateur, string? Erreur = null);

/// <summary>Échanges avec les microservices Clients, Catalogue et Utilisateurs nécessaires à une vente.</summary>
public interface IReferentielsExternes
{
    /// <summary>Retourne le motif du refus (client ou vendeur inexistant, service injoignable), ou null si tout est valide.</summary>
    Task<string?> TrouverReferenceInvalideAsync(int clientId, int utilisateurId);

    /// <summary>Lit l'ordinateur dans le catalogue pour connaître son nom, son prix et son stock actuels.</summary>
    Task<OrdinateurConsulte> ObtenirOrdinateurAsync(int ordinateurId);

    /// <summary>Retire la quantité vendue du stock du catalogue. Retourne le motif de l'échec, ou null en cas de succès.</summary>
    Task<string?> RetirerDuStockAsync(Ordinateur ordinateur, int quantite);
}
