using RepairIT.Shared.Requests;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Services;

/// <summary>Indicateurs commerciaux : chiffre d'affaires, produits les plus vendus, statistiques et tableau de bord.</summary>
public interface IStatistiquesVentesService
{
    /// <summary>
    /// Chiffre d'affaires de la période, mois par mois. Si la période est bornée des deux côtés, les mois sans vente
    /// apparaissent avec un montant nul (courbe continue).
    /// </summary>
    Task<ChiffreAffaires> CalculerChiffreAffairesAsync(FiltreVentes filtre);

    Task<byte[]> ExporterChiffreAffairesAsync(FiltreVentes filtre);

    Task<IReadOnlyList<ProduitVendu>> ListerTopProduitsAsync(FiltreVentes filtre, int nombre);

    Task<byte[]> ExporterTopProduitsAsync(FiltreVentes filtre, int nombre);

    Task<StatistiquesVentes> CalculerStatistiquesAsync(FiltreVentes filtre);

    /// <summary>CA du mois en cours et des 12 derniers mois, statistiques globales, top 5 et 10 dernières ventes.</summary>
    Task<TableauDeBord> ObtenirTableauDeBordAsync();
}
