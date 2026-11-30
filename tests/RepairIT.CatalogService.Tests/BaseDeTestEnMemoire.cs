using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Data;

namespace RepairIT.CatalogService.Tests;

/// <summary>Fournit un contexte EF Core sur une base en mémoire, propre à chaque test (aucun serveur PostgreSQL requis).</summary>
public abstract class BaseDeTestEnMemoire : IDisposable
{
    protected CatalogDbContext Contexte { get; } = new(
        new DbContextOptionsBuilder<CatalogDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    public void Dispose()
    {
        Contexte.Dispose();
        GC.SuppressFinalize(this);
    }
}
