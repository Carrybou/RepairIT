using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Repositories;

/// <summary>
/// Accès aux données des ventes (isolé du métier pour pouvoir le simuler dans les tests).
/// Les agrégats sont calculés par la base via LINQ (GROUP BY, SUM, COUNT) : seules les lignes de résultat transitent.
/// </summary>
public interface IVenteRepository
{
    /// <summary>Ventes correspondant au filtre, les plus récentes en premier (limitées à <paramref name="nombreMaximum"/> si fourni).</summary>
    Task<List<Vente>> ListerAsync(FiltreVentes filtre, int? nombreMaximum = null);

    Task<Vente?> TrouverParIdAsync(int id);

    Task AjouterAsync(Vente vente);

    /// <summary>Chiffre d'affaires de chaque mois ayant au moins une vente, du plus ancien au plus récent.</summary>
    Task<List<ChiffreAffairesMensuel>> CalculerChiffreAffairesParMoisAsync(FiltreVentes filtre);

    /// <summary>Les <paramref name="nombre"/> ordinateurs les plus vendus (en quantité, puis en chiffre d'affaires).</summary>
    Task<List<ProduitVendu>> ListerTopProduitsAsync(FiltreVentes filtre, int nombre);

    Task<StatistiquesVentes> CalculerStatistiquesAsync(FiltreVentes filtre);
}
