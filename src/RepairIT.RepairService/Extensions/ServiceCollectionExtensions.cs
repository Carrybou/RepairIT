using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Options;
using RepairIT.RepairService.Repositories;
using RepairIT.RepairService.Services;
using RepairIT.RepairService.ServicesExternes;

namespace RepairIT.RepairService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AjouterGestionReparations(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RepairDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("RepairDb")));

        var sectionServicesExternes = configuration.GetSection(ServicesExternesOptions.Section);
        services.Configure<ServicesExternesOptions>(sectionServicesExternes);
        var delaiMaximal = sectionServicesExternes.Get<ServicesExternesOptions>()?.DelaiMaximalSecondes ?? 5;

        // Client HTTP typé : la fabrique gère la durée de vie des connexions vers les autres microservices.
        services.AddHttpClient<IVerificateurReferences, VerificateurReferencesHttp>(client =>
            client.Timeout = TimeSpan.FromSeconds(delaiMaximal));

        // TimeProvider injecté plutôt que DateTime.UtcNow : les dates deviennent contrôlables dans les tests.
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IReparationRepository, ReparationRepository>();
        services.AddScoped<ITypeReparationRepository, TypeReparationRepository>();
        services.AddScoped<IReparationService, ReparationService>();
        services.AddScoped<ITypeReparationService, TypeReparationService>();
        services.AddScoped<RepairDbInitializer>();

        return services;
    }

    public static async Task InitialiserBaseDeDonneesAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<RepairDbInitializer>().InitialiserAsync();
    }
}
