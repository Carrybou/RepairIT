using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.CustomerService.Repositories;
using RepairIT.CustomerService.Services;

namespace RepairIT.CustomerService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AjouterGestionClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CustomerDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("CustomerDb")));

        // TimeProvider injecté plutôt que DateTime.UtcNow : les dates deviennent contrôlables dans les tests.
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<CustomerDbInitializer>();

        return services;
    }

    public static async Task InitialiserBaseDeDonneesAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<CustomerDbInitializer>().InitialiserAsync();
    }
}
