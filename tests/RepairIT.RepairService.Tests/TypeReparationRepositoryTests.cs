using RepairIT.RepairService.Repositories;

namespace RepairIT.RepairService.Tests;

public class TypeReparationRepositoryTests : BaseDeTestEnMemoire
{
    private readonly TypeReparationRepository repository;

    public TypeReparationRepositoryTests()
    {
        repository = new TypeReparationRepository(Contexte);
    }

    [Fact]
    public async Task ListerAsync_RetourneLesTypesParOrdreAlphabetique()
    {
        await repository.AjouterAsync(ReparationFabrique.Type("Suppression virus"));
        await repository.AjouterAsync(ReparationFabrique.Type("Diagnostic"));

        var types = await repository.ListerAsync();

        Assert.Equal(["Diagnostic", "Suppression virus"], types.Select(t => t.Libelle));
    }

    [Fact]
    public async Task LibelleExisteAsync_IgnoreLaCasseEtLeTypeExclu()
    {
        var diagnostic = ReparationFabrique.Type("Diagnostic");
        await repository.AjouterAsync(diagnostic);

        Assert.True(await repository.LibelleExisteAsync("DIAGNOSTIC", idExclu: 0));
        Assert.False(await repository.LibelleExisteAsync("Diagnostic", idExclu: diagnostic.Id));
        Assert.False(await repository.LibelleExisteAsync("Changement RAM", idExclu: 0));
    }

    [Fact]
    public async Task SauvegarderAsync_PersisteLeNouveauTarif()
    {
        var type = ReparationFabrique.Type(tarif: 50m);
        await repository.AjouterAsync(type);

        type.TarifIndicatif = 65m;
        await repository.SauvegarderAsync();
        Contexte.ChangeTracker.Clear();

        Assert.Equal(65m, (await repository.TrouverParIdAsync(type.Id))!.TarifIndicatif);
    }
}
