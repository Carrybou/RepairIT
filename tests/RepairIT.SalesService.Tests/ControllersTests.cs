using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Tests;

public class VentesControllerTests
{
    private readonly Mock<IVenteService> service = new();
    private readonly VentesController controller;
    private readonly EnregistrerVenteRequest requete = new(1, 3, 2);

    public VentesControllerTests()
    {
        controller = new VentesController(service.Object);
    }

    [Fact]
    public async Task Lister_RetourneOkAvecLHistorique()
    {
        var filtre = new FiltreVentes { ClientId = 1 };
        service.Setup(s => s.ListerAsync(filtre)).ReturnsAsync([VenteFabrique.Creer(DateTime.UtcNow, id: 1)]);

        var ok = Assert.IsType<OkObjectResult>((await controller.Lister(filtre)).Result);

        Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<Vente>>(ok.Value));
    }

    [Theory]
    [InlineData(true, typeof(OkObjectResult))]
    [InlineData(false, typeof(NotFoundResult))]
    public async Task ObtenirParId_RetourneLeCodeAdapte(bool existe, Type typeAttendu)
    {
        service.Setup(s => s.ObtenirParIdAsync(1)).ReturnsAsync(existe ? VenteFabrique.Creer(DateTime.UtcNow, id: 1) : null);

        Assert.IsType(typeAttendu, (await controller.ObtenirParId(1)).Result);
    }

    [Fact]
    public async Task Enregistrer_Succes_Retourne201AvecLaVente()
    {
        var vente = VenteFabrique.Creer(DateTime.UtcNow, id: 12);
        service.Setup(s => s.EnregistrerAsync(requete)).ReturnsAsync(ResultatOperation<Vente>.Succes(vente));

        var cree = Assert.IsType<CreatedAtActionResult>((await controller.Enregistrer(requete)).Result);

        Assert.Equal(nameof(VentesController.ObtenirParId), cree.ActionName);
        Assert.Same(vente, cree.Value);
    }

    [Fact]
    public async Task Enregistrer_ReferenceInvalide_Retourne422()
    {
        service.Setup(s => s.EnregistrerAsync(requete)).ReturnsAsync(ResultatOperation<Vente>.Invalide("Client 1 introuvable."));

        var refus = Assert.IsType<UnprocessableEntityObjectResult>((await controller.Enregistrer(requete)).Result);

        Assert.Equal("Client 1 introuvable.", refus.Value);
    }

    [Fact]
    public async Task Enregistrer_StockInsuffisant_Retourne409()
    {
        service.Setup(s => s.EnregistrerAsync(requete)).ReturnsAsync(ResultatOperation<Vente>.Conflit("Stock insuffisant"));

        Assert.IsType<ConflictObjectResult>((await controller.Enregistrer(requete)).Result);
    }

    [Fact]
    public void EnReponseHttp_Introuvable_Retourne404()
    {
        Assert.IsType<NotFoundResult>(controller.EnReponseHttp(ResultatOperation<Vente>.Introuvable()));
    }
}

public class StatistiquesVentesControllerTests
{
    private readonly Mock<IStatistiquesVentesService> service = new();
    private readonly StatistiquesVentesController controller;
    private readonly FiltreVentes filtre = new() { Du = new DateTime(2026, 1, 1) };

    public StatistiquesVentesControllerTests()
    {
        controller = new StatistiquesVentesController(service.Object);
    }

    [Fact]
    public async Task ChiffreAffairesTopProduitsEtStatistiques_RetournentOk()
    {
        service.Setup(s => s.CalculerChiffreAffairesAsync(filtre)).ReturnsAsync(new ChiffreAffaires(10m, 1, []));
        service.Setup(s => s.ListerTopProduitsAsync(filtre, 3)).ReturnsAsync([new ProduitVendu(1, "PC", 1, 10m)]);
        service.Setup(s => s.CalculerStatistiquesAsync(filtre)).ReturnsAsync(new StatistiquesVentes(1, 1, 10m, 10m, 1, []));

        Assert.IsType<ChiffreAffaires>(Assert.IsType<OkObjectResult>((await controller.ChiffreAffaires(filtre)).Result).Value);
        Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<ProduitVendu>>(
            Assert.IsType<OkObjectResult>((await controller.TopProduits(filtre, 3)).Result).Value));
        Assert.IsType<StatistiquesVentes>(Assert.IsType<OkObjectResult>((await controller.Statistiques(filtre)).Result).Value);
    }

    [Fact]
    public async Task Exports_RetournentDesFichiersCsv()
    {
        service.Setup(s => s.ExporterChiffreAffairesAsync(filtre)).ReturnsAsync([1, 2]);
        service.Setup(s => s.ExporterTopProduitsAsync(filtre, 5)).ReturnsAsync([3]);

        var chiffreAffaires = Assert.IsType<FileContentResult>(await controller.ExporterChiffreAffaires(filtre));
        var topProduits = Assert.IsType<FileContentResult>(await controller.ExporterTopProduits(filtre));

        Assert.Equal(("chiffre-affaires.csv", "text/csv; charset=utf-8"), (chiffreAffaires.FileDownloadName, chiffreAffaires.ContentType));
        Assert.Equal("top-produits.csv", topProduits.FileDownloadName);
        Assert.Equal([3], topProduits.FileContents);
    }
}

public class TableauDeBordControllerTests
{
    [Fact]
    public async Task Obtenir_RetourneOkAvecLeTableauDeBord()
    {
        var service = new Mock<IStatistiquesVentesService>();
        var tableau = new TableauDeBord(0m, new ChiffreAffaires(0m, 0, []), new StatistiquesVentes(0, 0, 0m, 0m, 0, []), [], []);
        service.Setup(s => s.ObtenirTableauDeBordAsync()).ReturnsAsync(tableau);

        var ok = Assert.IsType<OkObjectResult>((await new TableauDeBordController(service.Object).Obtenir()).Result);

        Assert.Same(tableau, ok.Value);
    }
}
