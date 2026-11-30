using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Extensions;
using RepairIT.RepairService.Options;
using RepairIT.RepairService.Services;
using RepairIT.RepairService.ServicesExternes;

namespace RepairIT.RepairService.Tests;

public class InjectionDependancesTests
{
    [Fact]
    public void AjouterGestionReparations_EnregistreToutesLesDependancesEtLitLaConfiguration()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:RepairDb"] = "Host=localhost;Database=test",
            ["ServicesExternes:Clients"] = "http://clients-test"
        }).Build();
        var services = new ServiceCollection().AddLogging().AjouterGestionReparations(configuration);

        // ValidateOnBuild : échoue si une dépendance manque ou si une durée de vie est incohérente.
        using var fournisseur = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var scope = fournisseur.CreateScope();

        Assert.IsType<ReparationService>(scope.ServiceProvider.GetRequiredService<IReparationService>());
        Assert.IsType<TypeReparationService>(scope.ServiceProvider.GetRequiredService<ITypeReparationService>());
        Assert.IsType<VerificateurReferencesHttp>(scope.ServiceProvider.GetRequiredService<IVerificateurReferences>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<RepairDbInitializer>());
        Assert.Equal("http://clients-test", fournisseur.GetRequiredService<IOptions<ServicesExternesOptions>>().Value.Clients);
    }
}
