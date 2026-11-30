using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Repositories;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Tests;

public class TypeReparationServiceTests
{
    private readonly Mock<ITypeReparationRepository> repository = new();
    private readonly TypeReparationService service;

    public TypeReparationServiceTests()
    {
        service = new TypeReparationService(repository.Object, NullLogger<TypeReparationService>.Instance);
    }

    [Fact]
    public async Task AjouterAsync_LibelleLibre_AjouteLeTypeSansEspacesSuperflus()
    {
        var resultat = await service.AjouterAsync(new TypeReparationRequest("  Changement clavier ", 89m));

        Assert.Equal(IssueOperation.Succes, resultat.Issue);
        Assert.Equal("Changement clavier", resultat.Valeur!.Libelle);
        Assert.Equal(89m, resultat.Valeur.TarifIndicatif);
        repository.Verify(r => r.AjouterAsync(resultat.Valeur), Times.Once);
    }

    [Fact]
    public async Task AjouterAsync_LibelleDejaUtilise_RetourneConflitSansAjouter()
    {
        repository.Setup(r => r.LibelleExisteAsync("Diagnostic", 0)).ReturnsAsync(true);

        var resultat = await service.AjouterAsync(new TypeReparationRequest("Diagnostic", 39m));

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        repository.Verify(r => r.AjouterAsync(It.IsAny<TypeReparation>()), Times.Never);
    }

    [Fact]
    public async Task ModifierAsync_TypeExistant_MetAJourLibelleEtTarif()
    {
        var existant = ReparationFabrique.Type("Diagnostic", 39m, id: 1);
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(existant);

        var resultat = await service.ModifierAsync(1, new TypeReparationRequest("Diagnostic complet", 45m));

        Assert.Equal(IssueOperation.Succes, resultat.Issue);
        Assert.Equal(("Diagnostic complet", 45m), (existant.Libelle, existant.TarifIndicatif));
        repository.Verify(r => r.SauvegarderAsync(), Times.Once);
    }

    [Fact]
    public async Task ModifierAsync_LibellePrisParUnAutreType_RetourneConflit()
    {
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(ReparationFabrique.Type("Diagnostic", id: 1));
        repository.Setup(r => r.LibelleExisteAsync("Changement SSD", 1)).ReturnsAsync(true);

        var resultat = await service.ModifierAsync(1, new TypeReparationRequest("Changement SSD", 45m));

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        repository.Verify(r => r.SauvegarderAsync(), Times.Never);
    }

    [Fact]
    public async Task ModifierAsync_TypeInexistant_RetourneIntrouvable()
    {
        var resultat = await service.ModifierAsync(404, new TypeReparationRequest("Diagnostic", 39m));

        Assert.Equal(IssueOperation.Introuvable, resultat.Issue);
    }

    [Fact]
    public async Task ListerEtObtenirParId_DeleguentAuRepository()
    {
        var type = ReparationFabrique.Type(id: 2);
        repository.Setup(r => r.ListerAsync()).ReturnsAsync([type]);
        repository.Setup(r => r.TrouverParIdAsync(2)).ReturnsAsync(type);

        Assert.Single(await service.ListerAsync());
        Assert.Same(type, await service.ObtenirParIdAsync(2));
    }
}
