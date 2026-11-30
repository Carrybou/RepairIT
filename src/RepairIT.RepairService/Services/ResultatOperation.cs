namespace RepairIT.RepairService.Services;

public enum IssueOperation
{
    Succes,
    /// <summary>La ressource visée n'existe pas.</summary>
    Introuvable,
    /// <summary>La demande référence des données inexistantes (type, client, ordinateur, utilisateur).</summary>
    Invalide,
    /// <summary>La demande est contraire à l'état actuel (transition de statut interdite, libellé déjà pris…).</summary>
    Conflit
}

/// <summary>Issue d'une opération métier : la valeur produite en cas de succès, sinon le motif du refus.</summary>
public record ResultatOperation<T>(IssueOperation Issue, T? Valeur = default, string? Erreur = null)
{
    public static ResultatOperation<T> Succes(T valeur) => new(IssueOperation.Succes, valeur);

    public static ResultatOperation<T> Introuvable() => new(IssueOperation.Introuvable);

    public static ResultatOperation<T> Invalide(string erreur) => new(IssueOperation.Invalide, Erreur: erreur);

    public static ResultatOperation<T> Conflit(string erreur) => new(IssueOperation.Conflit, Erreur: erreur);
}
