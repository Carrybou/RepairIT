using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Data;

namespace RepairIT.SalesService.Tests;

public class SalesDbInitializerTests : BaseDeTestEnMemoire
{
    [Fact]
    public async Task InsererDonneesDeDemonstrationAsync_BaseVide_InsereDesVentesCoherentesUneSeuleFois()
    {
        var maintenant = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(maintenant);
        var initializer = new SalesDbInitializer(Contexte, horloge.Object, NullLogger<SalesDbInitializer>.Instance);

        await initializer.InsererDonneesDeDemonstrationAsync();
        var ventes = await Contexte.Ventes.ToListAsync();
        await initializer.InsererDonneesDeDemonstrationAsync();

        Assert.NotEmpty(ventes);
        Assert.Equal(ventes.Count, await Contexte.Ventes.CountAsync());
        Assert.All(ventes, v => Assert.Equal(v.PrixUnitaire * v.Quantite, v.Montant));
        Assert.All(ventes, v => Assert.InRange(v.DateVente, maintenant.UtcDateTime.AddMonths(-6), maintenant.UtcDateTime));
    }
}
