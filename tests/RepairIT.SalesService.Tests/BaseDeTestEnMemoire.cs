using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;

namespace RepairIT.SalesService.Tests;

/// <summary>Fournit un contexte EF Core sur une base en mémoire, propre à chaque test (aucun serveur PostgreSQL requis).</summary>
public abstract class BaseDeTestEnMemoire : IDisposable
{
    protected SalesDbContext Contexte { get; } = new(
        new DbContextOptionsBuilder<SalesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    public void Dispose()
    {
        Contexte.Dispose();
        GC.SuppressFinalize(this);
    }
}
