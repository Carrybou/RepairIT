using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.CatalogService.Data;

namespace RepairIT.CatalogService.Tests;

public class CatalogDbInitializerTests : BaseDeTestEnMemoire
{
    [Fact]
    public async Task InsererDonneesDeDemonstrationAsync_BaseVide_InsereLeCatalogueDeDemonstrationUneSeuleFois()
    {
        var initializer = new CatalogDbInitializer(Contexte, NullLogger<CatalogDbInitializer>.Instance);

        await initializer.InsererDonneesDeDemonstrationAsync();
        var nombreApresPremiereInitialisation = await Contexte.Ordinateurs.CountAsync();
        await initializer.InsererDonneesDeDemonstrationAsync();

        Assert.True(nombreApresPremiereInitialisation > 0);
        Assert.Equal(nombreApresPremiereInitialisation, await Contexte.Ordinateurs.CountAsync());
    }
}
