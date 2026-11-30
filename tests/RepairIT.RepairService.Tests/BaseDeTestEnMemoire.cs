using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;

namespace RepairIT.RepairService.Tests;

/// <summary>Fournit un contexte EF Core sur une base en mémoire, propre à chaque test (aucun serveur PostgreSQL requis).</summary>
public abstract class BaseDeTestEnMemoire : IDisposable
{
    protected RepairDbContext Contexte { get; } = new(
        new DbContextOptionsBuilder<RepairDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    public void Dispose()
    {
        Contexte.Dispose();
        GC.SuppressFinalize(this);
    }
}
