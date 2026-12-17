using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Repositories;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Requests;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Tests;

public class StatistiquesVentesServiceTests
{
    private static readonly DateTimeOffset Maintenant = new(2026, 12, 15, 10, 30, 0, TimeSpan.Zero);

    private readonly Mock<IVenteRepository> ventes = new();
    private readonly StatistiquesVentesService service;

    public StatistiquesVentesServiceTests()
    {
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(Maintenant);
        service = new StatistiquesVentesService(ventes.Object, horloge.Object, NullLogger<StatistiquesVentesService>.Instance);
    }

    private static string LireCsv(byte[] contenu) => Encoding.UTF8.GetString(contenu).TrimStart('﻿');

    [Fact]
    public async Task CalculerChiffreAffairesAsync_PeriodeBornee_AjouteLesMoisSansVente()
    {
        var filtre = new FiltreVentes { Du = new DateTime(2026, 9, 10), Au = new DateTime(2026, 12, 5) };
        ventes.Setup(v => v.CalculerChiffreAffairesParMoisAsync(filtre)).ReturnsAsync(
        [
            new ChiffreAffairesMensuel(2026, 9, 2, 1000m),
            new ChiffreAffairesMensuel(2026, 11, 1, 500m)
        ]);

        var chiffreAffaires = await service.CalculerChiffreAffairesAsync(filtre);

        Assert.Equal(1500m, chiffreAffaires.Total);
        Assert.Equal(3, chiffreAffaires.NombreVentes);
        Assert.Equal([9, 10, 11, 12], chiffreAffaires.ParMois.Select(m => m.Mois));
        Assert.Equal([1000m, 0m, 500m, 0m], chiffreAffaires.ParMois.Select(m => m.Montant));
    }

    [Fact]
    public async Task CalculerChiffreAffairesAsync_PeriodeOuverte_GardeLesSeulsMoisAvecVentes()
    {
        var filtre = new FiltreVentes();
        ventes.Setup(v => v.CalculerChiffreAffairesParMoisAsync(filtre)).ReturnsAsync(
        [
            new ChiffreAffairesMensuel(2026, 1, 1, 200m),
            new ChiffreAffairesMensuel(2026, 6, 1, 300m)
        ]);

        var chiffreAffaires = await service.CalculerChiffreAffairesAsync(filtre);

        Assert.Equal(2, chiffreAffaires.ParMois.Count);
        Assert.Equal(500m, chiffreAffaires.Total);
    }

    [Fact]
    public async Task ExporterChiffreAffairesAsync_GenereUneLigneParMoisEtUnTotal()
    {
        var filtre = new FiltreVentes();
        ventes.Setup(v => v.CalculerChiffreAffairesParMoisAsync(filtre)).ReturnsAsync(
        [
            new ChiffreAffairesMensuel(2026, 10, 2, 1500.5m),
            new ChiffreAffairesMensuel(2026, 11, 1, 899m)
        ]);

        var lignes = LireCsv(await service.ExporterChiffreAffairesAsync(filtre)).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(
        [
            "Période;Nombre de ventes;Chiffre d'affaires (€)",
            "2026-10;2;1500,5",
            "2026-11;1;899",
            "Total;3;2399,5"
        ], lignes);
    }

    [Fact]
    public async Task ExporterTopProduitsAsync_NumeroteLeClassement()
    {
        var filtre = new FiltreVentes();
        ventes.Setup(v => v.ListerTopProduitsAsync(filtre, 2)).ReturnsAsync(
        [
            new ProduitVendu(4, "OptiPlex 7010", 6, 5394m),
            new ProduitVendu(3, "ThinkPad T14", 4, 5160m)
        ]);

        var lignes = LireCsv(await service.ExporterTopProduitsAsync(filtre, 2)).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("Rang;Id ordinateur;Ordinateur;Quantité vendue;Chiffre d'affaires (€)", lignes[0]);
        Assert.Equal("1;4;OptiPlex 7010;6;5394", lignes[1]);
        Assert.Equal("2;3;ThinkPad T14;4;5160", lignes[2]);
    }

    [Fact]
    public async Task ListerTopProduitsAsync_EtCalculerStatistiquesAsync_DeleguentAuRepository()
    {
        var filtre = new FiltreVentes { UtilisateurId = 2 };
        var statistiques = new StatistiquesVentes(1, 1, 10m, 10m, 1, []);
        ventes.Setup(v => v.ListerTopProduitsAsync(filtre, 3)).ReturnsAsync([new ProduitVendu(1, "PC", 1, 10m)]);
        ventes.Setup(v => v.CalculerStatistiquesAsync(filtre)).ReturnsAsync(statistiques);

        Assert.Single(await service.ListerTopProduitsAsync(filtre, 3));
        Assert.Same(statistiques, await service.CalculerStatistiquesAsync(filtre));
    }

    [Fact]
    public async Task ObtenirTableauDeBordAsync_AssembleLesIndicateursDesDouzeDerniersMois()
    {
        FiltreVentes? filtreChiffreAffaires = null;
        ventes.Setup(v => v.CalculerChiffreAffairesParMoisAsync(It.IsAny<FiltreVentes>()))
            .Callback<FiltreVentes>(f => filtreChiffreAffaires = f)
            .ReturnsAsync([new ChiffreAffairesMensuel(2026, 12, 2, 3000m), new ChiffreAffairesMensuel(2026, 3, 1, 800m)]);
        ventes.Setup(v => v.CalculerStatistiquesAsync(It.IsAny<FiltreVentes>())).ReturnsAsync(new StatistiquesVentes(3, 3, 3800m, 1266.67m, 2, []));
        ventes.Setup(v => v.ListerTopProduitsAsync(It.IsAny<FiltreVentes>(), 5)).ReturnsAsync([]);
        ventes.Setup(v => v.ListerAsync(It.IsAny<FiltreVentes>(), 10)).ReturnsAsync([]);

        var tableau = await service.ObtenirTableauDeBordAsync();

        Assert.Equal(new DateTime(2026, 1, 1), filtreChiffreAffaires!.Du);
        Assert.Equal(new DateTime(2026, 12, 15), filtreChiffreAffaires.Au);
        Assert.Equal(12, tableau.ChiffreAffairesDouzeDerniersMois.ParMois.Count);
        Assert.Equal(3000m, tableau.ChiffreAffairesMoisEnCours);
        Assert.Equal(3800m, tableau.Statistiques.ChiffreAffaires);
        ventes.Verify(v => v.ListerTopProduitsAsync(It.IsAny<FiltreVentes>(), 5), Times.Once);
        ventes.Verify(v => v.ListerAsync(It.IsAny<FiltreVentes>(), 10), Times.Once);
    }
}
