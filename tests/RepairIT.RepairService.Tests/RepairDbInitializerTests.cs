using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.RepairService.Data;

namespace RepairIT.RepairService.Tests;

public class RepairDbInitializerTests : BaseDeTestEnMemoire
{
    [Fact]
    public async Task InsererDonneesDeDemonstrationAsync_BaseVide_InsereLes9TypesDuSujetEtDesReparationsUneSeuleFois()
    {
        var initializer = new RepairDbInitializer(Contexte, NullLogger<RepairDbInitializer>.Instance);

        await initializer.InsererDonneesDeDemonstrationAsync();
        var nombreReparations = await Contexte.Reparations.CountAsync();
        await initializer.InsererDonneesDeDemonstrationAsync();

        Assert.Equal(9, await Contexte.TypesReparation.CountAsync());
        Assert.True(nombreReparations > 0);
        Assert.Equal(nombreReparations, await Contexte.Reparations.CountAsync());
        Assert.Contains(await Contexte.TypesReparation.ToListAsync(), t => t.Libelle == "Récupération de données");
    }
}
