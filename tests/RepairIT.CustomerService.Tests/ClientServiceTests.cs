using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.CustomerService.Repositories;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.CustomerService.Tests;

public class ClientServiceTests
{
    private static readonly DateTimeOffset Maintenant = new(2026, 11, 30, 10, 0, 0, TimeSpan.Zero);

    private readonly Mock<IClientRepository> repository = new();
    private readonly ClientService service;

    public ClientServiceTests()
    {
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(Maintenant);

        service = new ClientService(repository.Object, horloge.Object, NullLogger<ClientService>.Instance);
    }

    [Fact]
    public async Task AjouterAsync_NormaliseLaSaisieEtRenseigneLaDateDeCreation()
    {
        var requete = new ClientRequest(" Dupont ", " Jean ", " 06 12 34 56 78 ", " Jean.Dupont@Mail.FR ", " 1 rue de Paris ");

        var client = await service.AjouterAsync(requete);

        Assert.Equal("Dupont", client.Nom);
        Assert.Equal("Jean", client.Prenom);
        Assert.Equal("06 12 34 56 78", client.Telephone);
        Assert.Equal("jean.dupont@mail.fr", client.Email);
        Assert.Equal("1 rue de Paris", client.AdressePostale);
        Assert.Equal(Maintenant.UtcDateTime, client.DateCreation);
        repository.Verify(r => r.AjouterAsync(client), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task AjouterAsync_EmailAbsent_EstEnregistreCommeNull(string? email)
    {
        var client = await service.AjouterAsync(ClientFabrique.Requete(email: email));

        Assert.Null(client.Email);
    }

    [Fact]
    public async Task ModifierAsync_ClientExistant_AppliqueLaSaisieSansToucherIdNiDate()
    {
        var dateCreation = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var existant = ClientFabrique.Creer(nom: "Ancien", id: 3);
        existant.DateCreation = dateCreation;
        repository.Setup(r => r.TrouverParIdAsync(3)).ReturnsAsync(existant);

        var client = await service.ModifierAsync(3, ClientFabrique.Requete(nom: "Nouveau"));

        Assert.NotNull(client);
        Assert.Equal(3, client.Id);
        Assert.Equal("Nouveau", client.Nom);
        Assert.Equal(dateCreation, client.DateCreation);
        repository.Verify(r => r.SauvegarderAsync(), Times.Once);
    }

    [Fact]
    public async Task ModifierAsync_ClientInexistant_RetourneNullSansSauvegarder()
    {
        var client = await service.ModifierAsync(404, ClientFabrique.Requete());

        Assert.Null(client);
        repository.Verify(r => r.SauvegarderAsync(), Times.Never);
    }

    [Fact]
    public async Task ExporterCsvAsync_ProduitUnEnTeteEtUneLigneParClient()
    {
        repository.Setup(r => r.ListerAsync()).ReturnsAsync([ClientFabrique.Creer(id: 1), ClientFabrique.Creer(nom: "Martin", id: 2)]);

        var csv = Encoding.UTF8.GetString(await service.ExporterCsvAsync());
        var lignes = csv.TrimStart('﻿').Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lignes.Length);
        Assert.StartsWith("Id;Nom;Prénom;Téléphone;Email;Adresse postale", lignes[0]);
        Assert.StartsWith("2;Martin;Jean;", lignes[2]);
    }

    [Fact]
    public async Task ListerEtObtenirParId_DeleguentAuRepository()
    {
        var client = ClientFabrique.Creer(id: 5);
        repository.Setup(r => r.ListerAsync()).ReturnsAsync([client]);
        repository.Setup(r => r.TrouverParIdAsync(5)).ReturnsAsync(client);

        Assert.Single(await service.ListerAsync());
        Assert.Same(client, await service.ObtenirParIdAsync(5));
    }
}
