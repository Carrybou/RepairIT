using RepairIT.CustomerService.Repositories;

namespace RepairIT.CustomerService.Tests;

public class ClientRepositoryTests : BaseDeTestEnMemoire
{
    private readonly ClientRepository repository;

    public ClientRepositoryTests()
    {
        repository = new ClientRepository(Contexte);
    }

    [Fact]
    public async Task AjouterAsync_AttribueUnIdEtPersisteLeClient()
    {
        var client = ClientFabrique.Creer();

        await repository.AjouterAsync(client);

        Assert.True(client.Id > 0);
        Assert.NotNull(await repository.TrouverParIdAsync(client.Id));
    }

    [Fact]
    public async Task ListerAsync_RetourneLesClientsTriesParNomPuisPrenom()
    {
        await repository.AjouterAsync(ClientFabrique.Creer(nom: "Roux", prenom: "Léa"));
        await repository.AjouterAsync(ClientFabrique.Creer(nom: "Garcia", prenom: "Mathis"));
        await repository.AjouterAsync(ClientFabrique.Creer(nom: "Garcia", prenom: "Anna"));

        var clients = await repository.ListerAsync();

        Assert.Equal(["Anna", "Mathis", "Léa"], clients.Select(c => c.Prenom));
    }

    [Fact]
    public async Task SauvegarderAsync_PersisteLesModificationsDUnClientSuivi()
    {
        var client = ClientFabrique.Creer();
        await repository.AjouterAsync(client);

        client.Telephone = "07 00 00 00 00";
        await repository.SauvegarderAsync();
        Contexte.ChangeTracker.Clear();

        Assert.Equal("07 00 00 00 00", (await repository.TrouverParIdAsync(client.Id))!.Telephone);
    }
}
