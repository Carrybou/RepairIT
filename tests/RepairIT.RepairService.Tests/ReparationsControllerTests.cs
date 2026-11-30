using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Tests;

public class ReparationsControllerTests
{
    private readonly Mock<IReparationService> service = new();
    private readonly ReparationsController controller;
    private readonly EnregistrerReparationRequest requete = new(1, 1, 1, 1);

    public ReparationsControllerTests()
    {
        controller = new ReparationsController(service.Object);
    }

    [Fact]
    public async Task Lister_RetourneOkAvecLesReparationsFiltrees()
    {
        var filtre = new FiltreReparations(StatutReparation.EnCours);
        service.Setup(s => s.ListerAsync(filtre)).ReturnsAsync([ReparationFabrique.Creer(id: 1)]);

        var reponse = await controller.Lister(filtre);

        var ok = Assert.IsType<OkObjectResult>(reponse.Result);
        Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<Reparation>>(ok.Value));
    }

    [Theory]
    [InlineData(true, typeof(OkObjectResult))]
    [InlineData(false, typeof(NotFoundResult))]
    public async Task ObtenirParId_RetourneLeCodeAdapte(bool existe, Type typeAttendu)
    {
        service.Setup(s => s.ObtenirParIdAsync(1)).ReturnsAsync(existe ? ReparationFabrique.Creer(id: 1) : null);

        var reponse = await controller.ObtenirParId(1);

        Assert.IsType(typeAttendu, reponse.Result);
    }

    [Fact]
    public async Task Enregistrer_Succes_RetourneCreatedAvecLEmplacement()
    {
        service.Setup(s => s.EnregistrerAsync(requete))
            .ReturnsAsync(ResultatOperation<Reparation>.Succes(ReparationFabrique.Creer(id: 9)));

        var reponse = await controller.Enregistrer(requete);

        var created = Assert.IsType<CreatedAtActionResult>(reponse.Result);
        Assert.Equal(9, created.RouteValues!["id"]);
    }

    [Fact]
    public async Task Enregistrer_ReferenceInvalide_RetourneUnprocessableEntityAvecLeMotif()
    {
        service.Setup(s => s.EnregistrerAsync(requete))
            .ReturnsAsync(ResultatOperation<Reparation>.Invalide("Client 1 introuvable."));

        var reponse = await controller.Enregistrer(requete);

        var refus = Assert.IsType<UnprocessableEntityObjectResult>(reponse.Result);
        Assert.Equal("Client 1 introuvable.", refus.Value);
    }

    [Theory]
    [InlineData(IssueOperation.Succes, typeof(OkObjectResult))]
    [InlineData(IssueOperation.Introuvable, typeof(NotFoundResult))]
    [InlineData(IssueOperation.Conflit, typeof(ConflictObjectResult))]
    public async Task ChangerStatut_TraduitLIssueEnCodeHttp(IssueOperation issue, Type typeAttendu)
    {
        service.Setup(s => s.ChangerStatutAsync(1, StatutReparation.EnCours))
            .ReturnsAsync(new ResultatOperation<Reparation>(issue, ReparationFabrique.Creer(id: 1), "motif"));

        var reponse = await controller.ChangerStatut(1, new ChangerStatutRequest(StatutReparation.EnCours));

        Assert.IsType(typeAttendu, reponse.Result);
    }

    [Fact]
    public async Task Cloturer_SansCorps_TransmetUnMontantFinalNul()
    {
        service.Setup(s => s.CloturerAsync(1, null))
            .ReturnsAsync(ResultatOperation<Reparation>.Succes(ReparationFabrique.Creer(StatutReparation.Termine, id: 1)));

        var reponse = await controller.Cloturer(1, requete: null);

        Assert.IsType<OkObjectResult>(reponse.Result);
    }

    [Fact]
    public async Task Cloturer_AvecMontantFinal_LeTransmetAuService()
    {
        service.Setup(s => s.CloturerAsync(1, 80m)).ReturnsAsync(ResultatOperation<Reparation>.Introuvable());

        var reponse = await controller.Cloturer(1, new CloturerReparationRequest(80m));

        Assert.IsType<NotFoundResult>(reponse.Result);
    }

    [Fact]
    public async Task Archiver_RefusMetier_RetourneConflictAvecLeMotif()
    {
        service.Setup(s => s.ArchiverAsync(1)).ReturnsAsync(ResultatOperation<Reparation>.Conflit("Pas encore livrée."));

        var reponse = await controller.Archiver(1);

        Assert.Equal("Pas encore livrée.", Assert.IsType<ConflictObjectResult>(reponse.Result).Value);
    }
}
