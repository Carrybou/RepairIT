using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepairIT.CustomerService.Data;
using RepairIT.CustomerService.Extensions;
using RepairIT.CustomerService.Services;

namespace RepairIT.CustomerService.Tests;

public class InjectionDependancesTests
{
    [Fact]
    public void AjouterGestionClients_EnregistreToutesLesDependances()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:CustomerDb"] = "Host=localhost;Database=test"
        }).Build();
        var services = new ServiceCollection().AddLogging().AjouterGestionClients(configuration);

        // ValidateOnBuild : échoue si une dépendance manque ou si une durée de vie est incohérente.
        using var fournisseur = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var scope = fournisseur.CreateScope();

        Assert.IsType<ClientService>(scope.ServiceProvider.GetRequiredService<IClientService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<CustomerDbInitializer>());
    }
}
