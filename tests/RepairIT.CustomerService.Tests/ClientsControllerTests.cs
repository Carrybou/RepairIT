using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.CustomerService.Controllers;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.CustomerService.Tests;

public class ClientsControllerTests
{
    private readonly Mock<IClientService> service = new();
    private readonly ClientsController controller;

    public ClientsControllerTests()
    {
        controller = new ClientsController(service.Object);
    }

    [Fact]
    public async Task Lister_RetourneOkAvecLesClients()
    {
        service.Setup(s => s.ListerAsync()).ReturnsAsync([ClientFabrique.Creer(id: 1)]);

        var reponse = await controller.Lister();

        var ok = Assert.IsType<OkObjectResult>(reponse.Result);
        Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<Client>>(ok.Value));
    }

    [Theory]
    [InlineData(true, typeof(OkObjectResult))]
    [InlineData(false, typeof(NotFoundResult))]
    public async Task ObtenirParId_RetourneLeCodeAdapte(bool existe, Type typeAttendu)
    {
        service.Setup(s => s.ObtenirParIdAsync(1)).ReturnsAsync(existe ? ClientFabrique.Creer(id: 1) : null);

        var reponse = await controller.ObtenirParId(1);

        Assert.IsType(typeAttendu, reponse.Result);
    }

    [Fact]
    public async Task Ajouter_RetourneCreatedAvecLEmplacementDuNouveauClient()
    {
        var requete = ClientFabrique.Requete();
        service.Setup(s => s.AjouterAsync(requete)).ReturnsAsync(ClientFabrique.Creer(id: 7));

        var reponse = await controller.Ajouter(requete);

        var created = Assert.IsType<CreatedAtActionResult>(reponse.Result);
        Assert.Equal(7, created.RouteValues!["id"]);
    }

    [Theory]
    [InlineData(true, typeof(OkObjectResult))]
    [InlineData(false, typeof(NotFoundResult))]
    public async Task Modifier_RetourneLeCodeAdapte(bool existe, Type typeAttendu)
    {
        service.Setup(s => s.ModifierAsync(1, It.IsAny<ClientRequest>())).ReturnsAsync(existe ? ClientFabrique.Creer(id: 1) : null);

        var reponse = await controller.Modifier(1, ClientFabrique.Requete());

        Assert.IsType(typeAttendu, reponse.Result);
    }

    [Fact]
    public async Task Exporter_RetourneUnFichierCsv()
    {
        service.Setup(s => s.ExporterCsvAsync()).ReturnsAsync([1, 2, 3]);

        var reponse = await controller.Exporter();

        var fichier = Assert.IsType<FileContentResult>(reponse);
        Assert.Equal("clients.csv", fichier.FileDownloadName);
        Assert.StartsWith("text/csv", fichier.ContentType);
    }
}
