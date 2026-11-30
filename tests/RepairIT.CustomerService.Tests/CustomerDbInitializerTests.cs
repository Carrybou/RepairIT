using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.CustomerService.Data;

namespace RepairIT.CustomerService.Tests;

public class CustomerDbInitializerTests : BaseDeTestEnMemoire
{
    [Fact]
    public async Task InsererDonneesDeDemonstrationAsync_BaseVide_InsereLesClientsUneSeuleFois()
    {
        var initializer = new CustomerDbInitializer(Contexte, NullLogger<CustomerDbInitializer>.Instance);

        await initializer.InsererDonneesDeDemonstrationAsync();
        var nombreApresPremiereInitialisation = await Contexte.Clients.CountAsync();
        await initializer.InsererDonneesDeDemonstrationAsync();

        Assert.Equal(6, nombreApresPremiereInitialisation);
        Assert.Equal(6, await Contexte.Clients.CountAsync());
    }
}
