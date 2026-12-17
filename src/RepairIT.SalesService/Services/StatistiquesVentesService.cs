using RepairIT.SalesService.Repositories;
using RepairIT.Shared.Export;
using RepairIT.Shared.Requests;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Services;

public class StatistiquesVentesService(
    IVenteRepository ventes,
    TimeProvider horloge,
    ILogger<StatistiquesVentesService> logger) : IStatistiquesVentesService
{
    private const int TailleTopTableauDeBord = 5;
    private const int NombreDernieresVentes = 10;

    /// <summary>Ligne de l'export du chiffre d'affaires : un mois (« 2026-11 ») ou le total de la période.</summary>
    private record LigneChiffreAffaires(string Periode, int NombreVentes, decimal Montant);

    private static readonly ColonneCsv<LigneChiffreAffaires>[] ColonnesChiffreAffaires =
    [
        new("Période", l => l.Periode),
        new("Nombre de ventes", l => l.NombreVentes),
        new("Chiffre d'affaires (€)", l => l.Montant)
    ];

    private static readonly ColonneCsv<(int Rang, ProduitVendu Produit)>[] ColonnesTopProduits =
    [
        new("Rang", l => l.Rang),
        new("Id ordinateur", l => l.Produit.OrdinateurId),
        new("Ordinateur", l => l.Produit.NomOrdinateur),
        new("Quantité vendue", l => l.Produit.QuantiteVendue),
        new("Chiffre d'affaires (€)", l => l.Produit.ChiffreAffaires)
    ];

    public async Task<ChiffreAffaires> CalculerChiffreAffairesAsync(FiltreVentes filtre)
    {
        var moisAvecVentes = await ventes.CalculerChiffreAffairesParMoisAsync(filtre);
        var parMois = filtre is { Du: { } du, Au: { } au } && du <= au
            ? CompleterMoisSansVente(moisAvecVentes, du, au)
            : moisAvecVentes;

        return new ChiffreAffaires(parMois.Sum(m => m.Montant), parMois.Sum(m => m.NombreVentes), parMois);
    }

    public async Task<byte[]> ExporterChiffreAffairesAsync(FiltreVentes filtre)
    {
        var chiffreAffaires = await CalculerChiffreAffairesAsync(filtre);
        // Une ligne par mois puis une ligne de total, directement lisible dans Excel.
        var lignes = chiffreAffaires.ParMois
            .Select(m => new LigneChiffreAffaires($"{m.Annee}-{m.Mois:00}", m.NombreVentes, m.Montant))
            .Append(new LigneChiffreAffaires("Total", chiffreAffaires.NombreVentes, chiffreAffaires.Total));

        logger.LogInformation("Export du chiffre d'affaires ({NombreMois} mois)", chiffreAffaires.ParMois.Count);
        return ExportCsv.Generer(lignes, ColonnesChiffreAffaires);
    }

    public async Task<IReadOnlyList<ProduitVendu>> ListerTopProduitsAsync(FiltreVentes filtre, int nombre) =>
        await ventes.ListerTopProduitsAsync(filtre, nombre);

    public async Task<byte[]> ExporterTopProduitsAsync(FiltreVentes filtre, int nombre)
    {
        var produits = await ventes.ListerTopProduitsAsync(filtre, nombre);

        logger.LogInformation("Export du top {Nombre} des produits vendus", produits.Count);
        // Le rang correspond à la position dans le classement déjà trié par la base.
        return ExportCsv.Generer(produits.Select((produit, index) => (index + 1, produit)), ColonnesTopProduits);
    }

    public Task<StatistiquesVentes> CalculerStatistiquesAsync(FiltreVentes filtre) => ventes.CalculerStatistiquesAsync(filtre);

    public async Task<TableauDeBord> ObtenirTableauDeBordAsync()
    {
        var aujourdhui = horloge.GetUtcNow().UtcDateTime.Date;
        var debutDuMois = new DateTime(aujourdhui.Year, aujourdhui.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var toutesLesVentes = new FiltreVentes();

        // Appels séquentiels : ils partagent le même DbContext, qui n'accepte pas de requêtes simultanées.
        var douzeDerniersMois = await CalculerChiffreAffairesAsync(new FiltreVentes { Du = debutDuMois.AddMonths(-11), Au = aujourdhui });
        var statistiques = await ventes.CalculerStatistiquesAsync(toutesLesVentes);
        var topProduits = await ventes.ListerTopProduitsAsync(toutesLesVentes, TailleTopTableauDeBord);
        var dernieresVentes = await ventes.ListerAsync(toutesLesVentes, NombreDernieresVentes);

        var moisEnCours = douzeDerniersMois.ParMois[^1].Montant;
        return new TableauDeBord(moisEnCours, douzeDerniersMois, statistiques, topProduits, dernieresVentes);
    }

    /// <summary>Insère un mois à 0 € pour chaque mois de la période qui n'a enregistré aucune vente.</summary>
    private static List<ChiffreAffairesMensuel> CompleterMoisSansVente(List<ChiffreAffairesMensuel> moisAvecVentes, DateTime du, DateTime au)
    {
        var parCle = moisAvecVentes.ToDictionary(m => (m.Annee, m.Mois));
        var mois = new List<ChiffreAffairesMensuel>();
        for (var courant = new DateTime(du.Year, du.Month, 1); courant <= au; courant = courant.AddMonths(1))
        {
            mois.Add(parCle.GetValueOrDefault((courant.Year, courant.Month)) ?? new ChiffreAffairesMensuel(courant.Year, courant.Month, 0, 0m));
        }

        return mois;
    }
}
