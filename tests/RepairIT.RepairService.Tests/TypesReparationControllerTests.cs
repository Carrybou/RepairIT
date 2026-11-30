using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Tests;

public class TypesReparationControllerTests
{
    private readonly Mock<ITypeReparationService> service = new();
    private readonly TypesReparationController controller;
    private readonly TypeReparationRequest requete = new("Changement clavier", 89m);

    public TypesReparationControllerTests()
    {
        controller = new TypesReparationController(service.Object);
    }

    [Fact]
    public async Task Lister_RetourneOkAvecLesTypes()
    {
        service.Setup(s => s.ListerAsync()).ReturnsAsync([ReparationFabrique.Type(id: 1)]);

        var reponse = await controller.Lister();

        Assert.IsType<OkObjectResult>(reponse.Result);
    }

    [Theory]
    [InlineData(true, typeof(OkObjectResult))]
    [InlineData(false, typeof(NotFoundResult))]
    public async Task ObtenirParId_RetourneLeCodeAdapte(bool existe, Type typeAttendu)
    {
        service.Setup(s => s.ObtenirParIdAsync(1)).ReturnsAsync(existe ? ReparationFabrique.Type(id: 1) : null);

        var reponse = await controller.ObtenirParId(1);

        Assert.IsType(typeAttendu, reponse.Result);
    }

    [Fact]
    public async Task Ajouter_Succes_RetourneCreated()
    {
        service.Setup(s => s.AjouterAsync(requete))
            .ReturnsAsync(ResultatOperation<TypeReparation>.Succes(ReparationFabrique.Type(id: 10)));

        var reponse = await controller.Ajouter(requete);

        Assert.Equal(10, Assert.IsType<CreatedAtActionResult>(reponse.Result).RouteValues!["id"]);
    }

    [Fact]
    public async Task Ajouter_LibelleDejaUtilise_RetourneConflict()
    {
        service.Setup(s => s.AjouterAsync(requete)).ReturnsAsync(ResultatOperation<TypeReparation>.Conflit("Existe déjà."));

        var reponse = await controller.Ajouter(requete);

        Assert.IsType<ConflictObjectResult>(reponse.Result);
    }

    [Fact]
    public async Task Modifier_TypeInexistant_RetourneNotFound()
    {
        service.Setup(s => s.ModifierAsync(404, requete)).ReturnsAsync(ResultatOperation<TypeReparation>.Introuvable());

        var reponse = await controller.Modifier(404, requete);

        Assert.IsType<NotFoundResult>(reponse.Result);
    }
}
