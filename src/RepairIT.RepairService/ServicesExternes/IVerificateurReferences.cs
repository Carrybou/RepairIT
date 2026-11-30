namespace RepairIT.RepairService.ServicesExternes;

/// <summary>Vérifie auprès des autres microservices que les éléments référencés par une réparation existent.</summary>
public interface IVerificateurReferences
{
    /// <summary>Retourne le motif du refus (référence inexistante ou service injoignable), ou null si tout est valide.</summary>
    Task<string?> TrouverReferenceInvalideAsync(int clientId, int ordinateurId, int utilisateurId);
}
