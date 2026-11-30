using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Repositories;

public class ClientRepository(CustomerDbContext context) : IClientRepository
{
    public Task<List<Client>> ListerAsync() =>
        context.Clients.AsNoTracking().OrderBy(c => c.Nom).ThenBy(c => c.Prenom).ToListAsync();

    public Task<Client?> TrouverParIdAsync(int id) =>
        context.Clients.FirstOrDefaultAsync(c => c.Id == id);

    public async Task AjouterAsync(Client client)
    {
        context.Clients.Add(client);
        await context.SaveChangesAsync();
    }

    public Task SauvegarderAsync() => context.SaveChangesAsync();
}
