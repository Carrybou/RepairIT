using RepairIT.SalesService.Repositories;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.SalesService.Tests;

public class VenteRepositoryTests : BaseDeTestEnMemoire
{
    private readonly VenteRepository repository;

    public VenteRepositoryTests()
    {
        repository = new VenteRepository(Contexte);
    }

    private async Task<List<Vente>> InsererAsync(params Vente[] ventes)
    {
        Contexte.Ventes.AddRange(ventes);
        await Contexte.SaveChangesAsync();
        Contexte.ChangeTracker.Clear();
        return [.. ventes];
    }

    [Fact]
    public async Task AjouterAsync_PuisTrouverParIdAsync_RetrouveLaVente()
    {
        var vente = VenteFabrique.Creer(new DateTime(2026, 12, 1), prix: 899m);

        await repository.AjouterAsync(vente);

        Assert.True(vente.Id > 0);
        Assert.Equal(899m, (await repository.TrouverParIdAsync(vente.Id))!.Montant);
        Assert.Null(await repository.TrouverParIdAsync(999));
    }

    [Fact]
    public async Task ListerAsync_FiltreParPeriodeBornesIncluses_PlusRecentesEnPremier()
    {
        await InsererAsync(
            VenteFabrique.Creer(new DateTime(2026, 10, 31, 23, 0, 0)),
            VenteFabrique.Creer(new DateTime(2026, 11, 1, 0, 0, 0)),
            VenteFabrique.Creer(new DateTime(2026, 11, 30, 23, 59, 0)),
            VenteFabrique.Creer(new DateTime(2026, 12, 1, 0, 0, 0)));

        var ventes = await repository.ListerAsync(new FiltreVentes { Du = new DateTime(2026, 11, 1), Au = new DateTime(2026, 11, 30) });

        Assert.Equal([30, 1], ventes.Select(v => v.DateVente.Day));
    }

    [Fact]
    public async Task ListerAsync_FiltreParClientVendeurEtOrdinateur_EtLimiteLeNombre()
    {
        await InsererAsync(
            VenteFabrique.Creer(new DateTime(2026, 11, 1), clientId: 1, utilisateurId: 2, ordinateurId: 3),
            VenteFabrique.Creer(new DateTime(2026, 11, 2), clientId: 1, utilisateurId: 2, ordinateurId: 3),
            VenteFabrique.Creer(new DateTime(2026, 11, 3), clientId: 1, utilisateurId: 5, ordinateurId: 3),
            VenteFabrique.Creer(new DateTime(2026, 11, 4), clientId: 9, utilisateurId: 2, ordinateurId: 3),
            VenteFabrique.Creer(new DateTime(2026, 11, 5), clientId: 1, utilisateurId: 2, ordinateurId: 8));

        var filtre = new FiltreVentes { ClientId = 1, UtilisateurId = 2, OrdinateurId = 3 };

        Assert.Equal(2, (await repository.ListerAsync(filtre)).Count);
        Assert.Equal(2, Assert.Single(await repository.ListerAsync(filtre, nombreMaximum: 1)).DateVente.Day);
    }

    [Fact]
    public async Task CalculerChiffreAffairesParMoisAsync_RegroupeParMoisDansLOrdreChronologique()
    {
        await InsererAsync(
            VenteFabrique.Creer(new DateTime(2026, 11, 20), prix: 500m, quantite: 2),
            VenteFabrique.Creer(new DateTime(2025, 12, 3), prix: 300m),
            VenteFabrique.Creer(new DateTime(2026, 11, 2), prix: 100m));

        var mois = await repository.CalculerChiffreAffairesParMoisAsync(new FiltreVentes());

        Assert.Equal(2, mois.Count);
        Assert.Equal((2025, 12, 1, 300m), (mois[0].Annee, mois[0].Mois, mois[0].NombreVentes, mois[0].Montant));
        Assert.Equal((2026, 11, 2, 1100m), (mois[1].Annee, mois[1].Mois, mois[1].NombreVentes, mois[1].Montant));
    }

    [Fact]
    public async Task ListerTopProduitsAsync_ClasseParQuantiteVendueEtLimite()
    {
        var date = new DateTime(2026, 11, 15);
        await InsererAsync(
            VenteFabrique.Creer(date, ordinateurId: 1, prix: 1499m),
            VenteFabrique.Creer(date, ordinateurId: 4, prix: 899m, quantite: 3),
            VenteFabrique.Creer(date, ordinateurId: 4, prix: 899m),
            VenteFabrique.Creer(date, ordinateurId: 3, prix: 1290m, quantite: 2));

        var top = await repository.ListerTopProduitsAsync(new FiltreVentes(), 2);

        Assert.Equal([4, 3], top.Select(p => p.OrdinateurId));
        Assert.Equal(4, top[0].QuantiteVendue);
        Assert.Equal(3596m, top[0].ChiffreAffaires);
        Assert.Equal("PC 4", top[0].NomOrdinateur);
    }

    [Fact]
    public async Task CalculerStatistiquesAsync_CalculeLesIndicateursEtLeClassementDesVendeurs()
    {
        var date = new DateTime(2026, 11, 15);
        await InsererAsync(
            VenteFabrique.Creer(date, prix: 1000m, quantite: 2, clientId: 1, utilisateurId: 2),
            VenteFabrique.Creer(date, prix: 500m, clientId: 1, utilisateurId: 3),
            VenteFabrique.Creer(date, prix: 100m, clientId: 4, utilisateurId: 3));

        var statistiques = await repository.CalculerStatistiquesAsync(new FiltreVentes());

        Assert.Equal(3, statistiques.NombreVentes);
        Assert.Equal(4, statistiques.QuantiteVendue);
        Assert.Equal(2600m, statistiques.ChiffreAffaires);
        Assert.Equal(866.67m, statistiques.PanierMoyen);
        Assert.Equal(2, statistiques.NombreClients);
        Assert.Equal([2, 3], statistiques.ParVendeur.Select(v => v.UtilisateurId));
        Assert.Equal(2, statistiques.ParVendeur[1].NombreVentes);
    }

    [Fact]
    public async Task CalculerStatistiquesAsync_AucuneVente_RetourneDesZeros()
    {
        var statistiques = await repository.CalculerStatistiquesAsync(new FiltreVentes());

        Assert.Equal(0, statistiques.NombreVentes);
        Assert.Equal(0m, statistiques.PanierMoyen);
        Assert.Empty(statistiques.ParVendeur);
    }
}
