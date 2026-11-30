using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Regles;

/// <summary>
/// Transitions de statut autorisées pour une réparation :
/// En attente → Diagnostic → En cours → Terminé → Livré, avec annulation possible tant que le travail n'est pas terminé.
/// Placées dans Shared pour que le front puisse aussi n'afficher que les actions possibles.
/// </summary>
public static class CycleDeVieReparation
{
    private static readonly Dictionary<StatutReparation, StatutReparation[]> TransitionsAutorisees = new()
    {
        [StatutReparation.EnAttente] = [StatutReparation.Diagnostic, StatutReparation.EnCours, StatutReparation.Annule],
        [StatutReparation.Diagnostic] = [StatutReparation.EnCours, StatutReparation.Termine, StatutReparation.Annule],
        [StatutReparation.EnCours] = [StatutReparation.Termine, StatutReparation.Annule],
        [StatutReparation.Termine] = [StatutReparation.Livre],
        [StatutReparation.Livre] = [],
        [StatutReparation.Annule] = []
    };

    public static IReadOnlyList<StatutReparation> StatutsSuivants(StatutReparation statut) =>
        TransitionsAutorisees.GetValueOrDefault(statut, []);

    public static bool PeutPasser(StatutReparation actuel, StatutReparation suivant) =>
        StatutsSuivants(actuel).Contains(suivant);

    /// <summary>Le travail est fini (terminé, livré ou annulé) : la réparation a une date de clôture.</summary>
    public static bool EstCloture(StatutReparation statut) =>
        statut is StatutReparation.Termine or StatutReparation.Livre or StatutReparation.Annule;

    /// <summary>Plus aucune transition possible : la réparation peut être archivée.</summary>
    public static bool EstFinal(StatutReparation statut) => StatutsSuivants(statut).Count == 0;

    public static string Libelle(this StatutReparation statut) => statut switch
    {
        StatutReparation.EnAttente => "En attente",
        StatutReparation.Diagnostic => "Diagnostic",
        StatutReparation.EnCours => "En cours",
        StatutReparation.Termine => "Terminé",
        StatutReparation.Livre => "Livré",
        StatutReparation.Annule => "Annulé",
        _ => statut.ToString()
    };
}
