using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Extensions;
using RepairIT.SalesService.Options;
using RepairIT.SalesService.Services;
using RepairIT.SalesService.ServicesExternes;

namespace RepairIT.SalesService.Tests;

public class InjectionDependancesTests
{
    [Fact]
    public void AjouterGestionVentes_EnregistreToutesLesDependancesEtLitLaConfiguration()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:SalesDb"] = "Host=localhost;Database=test",
            ["ServicesExternes:Catalogue"] = "http://catalogue-test"
        }).Build();
        var services = new ServiceCollection().AddLogging().AjouterGestionVentes(configuration);

        // ValidateOnBuild : échoue si une dépendance manque ou si une durée de vie est incohérente.
        using var fournisseur = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var scope = fournisseur.CreateScope();

        Assert.IsType<VenteService>(scope.ServiceProvider.GetRequiredService<IVenteService>());
        Assert.IsType<StatistiquesVentesService>(scope.ServiceProvider.GetRequiredService<IStatistiquesVentesService>());
        Assert.IsType<ReferentielsExternesHttp>(scope.ServiceProvider.GetRequiredService<IReferentielsExternes>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<SalesDbInitializer>());
        Assert.Equal("http://catalogue-test", fournisseur.GetRequiredService<IOptions<ServicesExternesOptions>>().Value.Catalogue);
    }
}
