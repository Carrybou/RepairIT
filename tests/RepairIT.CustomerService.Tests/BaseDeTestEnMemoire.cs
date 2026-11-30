using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;

namespace RepairIT.CustomerService.Tests;

/// <summary>Fournit un contexte EF Core sur une base en mémoire, propre à chaque test (aucun serveur PostgreSQL requis).</summary>
public abstract class BaseDeTestEnMemoire : IDisposable
{
    protected CustomerDbContext Contexte { get; } = new(
        new DbContextOptionsBuilder<CustomerDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    public void Dispose()
    {
        Contexte.Dispose();
        GC.SuppressFinalize(this);
    }
}
