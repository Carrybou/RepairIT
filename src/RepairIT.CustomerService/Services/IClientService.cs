using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.CustomerService.Services;

/// <summary>Règles métier des clients (ajout, modification, consultation et export).</summary>
public interface IClientService
{
    Task<IReadOnlyList<Client>> ListerAsync();

    Task<Client?> ObtenirParIdAsync(int id);

    Task<Client> AjouterAsync(ClientRequest requete);

    /// <summary>Retourne le client modifié, ou null s'il n'existe pas.</summary>
    Task<Client?> ModifierAsync(int id, ClientRequest requete);

    /// <summary>Liste des clients au format CSV, prête à être ouverte dans Excel.</summary>
    Task<byte[]> ExporterCsvAsync();
}
