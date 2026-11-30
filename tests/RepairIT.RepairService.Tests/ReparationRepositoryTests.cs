using RepairIT.RepairService.Repositories;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Tests;

public class ReparationRepositoryTests : BaseDeTestEnMemoire
{
    private readonly ReparationRepository repository;

    public ReparationRepositoryTests()
    {
        repository = new ReparationRepository(Contexte);
    }

    private async Task AjouterReparationsAsync()
    {
        var type = ReparationFabrique.Type();
        var jour = ReparationFabrique.DateDepot;
        await repository.AjouterAsync(ReparationFabrique.Creer(StatutReparation.EnCours, clientId: 1, dateDepot: jour, type: type));
        await repository.AjouterAsync(ReparationFabrique.Creer(StatutReparation.EnAttente, clientId: 2, dateDepot: jour.AddDays(2), type: type));
        await repository.AjouterAsync(ReparationFabrique.Creer(StatutReparation.EnCours, clientId: 2, dateDepot: jour.AddDays(1), type: type));
        await repository.AjouterAsync(ReparationFabrique.Creer(StatutReparation.Livre, clientId: 1, dateDepot: jour.AddDays(-5),
            dateArchivage: jour, type: type));
        Contexte.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ListerAsync_SansFiltre_MasqueLesArchiveesEtTrieDuPlusRecentAuPlusAncien()
    {
        await AjouterReparationsAsync();

        var resultats = await repository.ListerAsync(new FiltreReparations());

        Assert.Equal([2, 3, 1], resultats.Select(r => r.Id));
        Assert.All(resultats, r => Assert.NotNull(r.TypeReparation));
    }

    [Fact]
    public async Task ListerAsync_InclureArchivees_RetourneToutesLesReparations()
    {
        await AjouterReparationsAsync();

        var resultats = await repository.ListerAsync(new FiltreReparations(InclureArchivees: true));

        Assert.Equal(4, resultats.Count);
    }

    [Fact]
    public async Task ListerAsync_FiltreParStatutEtClient_CombineLesCriteres()
    {
        await AjouterReparationsAsync();

        var resultats = await repository.ListerAsync(new FiltreReparations(StatutReparation.EnCours, ClientId: 2));

        Assert.Equal(3, Assert.Single(resultats).Id);
    }

    [Fact]
    public async Task TrouverParIdAsync_ChargeLeTypeDeReparation()
    {
        await AjouterReparationsAsync();

        var reparation = await repository.TrouverParIdAsync(1);

        Assert.Equal("Changement SSD", reparation?.TypeReparation?.Libelle);
    }

    [Fact]
    public async Task SauvegarderAsync_PersisteLesModificationsDUneReparationSuivie()
    {
        await AjouterReparationsAsync();
        var reparation = (await repository.TrouverParIdAsync(1))!;

        reparation.Statut = StatutReparation.Termine;
        await repository.SauvegarderAsync();
        Contexte.ChangeTracker.Clear();

        Assert.Equal(StatutReparation.Termine, (await repository.TrouverParIdAsync(1))!.Statut);
    }
}
