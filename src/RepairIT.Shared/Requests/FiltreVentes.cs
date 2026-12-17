namespace RepairIT.Shared.Requests;

/// <summary>
/// Critères facultatifs de l'historique et des statistiques de ventes (lus depuis la query string).
/// Les bornes de période sont incluses : Au = 2026-12-31 couvre toute la journée du 31.
/// </summary>
public class FiltreVentes
{
    public DateTime? Du { get; set; }

    public DateTime? Au { get; set; }

    public int? ClientId { get; set; }

    public int? UtilisateurId { get; set; }

    public int? OrdinateurId { get; set; }
}
