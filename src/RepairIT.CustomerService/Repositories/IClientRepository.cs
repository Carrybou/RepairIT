using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Repositories;

/// <summary>Accès aux données des clients (isolé du métier pour pouvoir le simuler dans les tests).</summary>
public interface IClientRepository
{
    Task<List<Client>> ListerAsync();

    Task<Client?> TrouverParIdAsync(int id);

    Task AjouterAsync(Client client);

    Task SauvegarderAsync();
}
