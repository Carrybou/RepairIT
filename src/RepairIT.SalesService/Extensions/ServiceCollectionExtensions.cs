using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Options;
using RepairIT.SalesService.Repositories;
using RepairIT.SalesService.Services;
using RepairIT.SalesService.ServicesExternes;

namespace RepairIT.SalesService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AjouterGestionVentes(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SalesDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("SalesDb")));

        var sectionServicesExternes = configuration.GetSection(ServicesExternesOptions.Section);
        services.Configure<ServicesExternesOptions>(sectionServicesExternes);
        var delaiMaximal = sectionServicesExternes.Get<ServicesExternesOptions>()?.DelaiMaximalSecondes ?? 5;

        // Client HTTP typé : la fabrique gère la durée de vie des connexions vers les autres microservices.
        services.AddHttpClient<IReferentielsExternes, ReferentielsExternesHttp>(client =>
            client.Timeout = TimeSpan.FromSeconds(delaiMaximal));

        // TimeProvider injecté plutôt que DateTime.UtcNow : les dates deviennent contrôlables dans les tests.
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IVenteRepository, VenteRepository>();
        services.AddScoped<IVenteService, VenteService>();
        services.AddScoped<IStatistiquesVentesService, StatistiquesVentesService>();
        services.AddScoped<SalesDbInitializer>();

        return services;
    }

    public static async Task InitialiserBaseDeDonneesAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<SalesDbInitializer>().InitialiserAsync();
    }
}
