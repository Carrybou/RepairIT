using Microsoft.EntityFrameworkCore;
using RepairIT.UserService.Data;

namespace RepairIT.UserService.Tests;

/// <summary>Fournit un contexte EF Core sur une base en mémoire, propre à chaque test (aucun serveur PostgreSQL requis).</summary>
public abstract class BaseDeTestEnMemoire : IDisposable
{
    protected UserDbContext Contexte { get; } = new(
        new DbContextOptionsBuilder<UserDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    public void Dispose()
    {
        Contexte.Dispose();
        GC.SuppressFinalize(this);
    }
}
