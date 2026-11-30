using RepairIT.CustomerService.Repositories;
using RepairIT.Shared.Export;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.CustomerService.Services;

// Les journaux ne contiennent que l'identifiant des clients, jamais leurs données personnelles (RGPD).
public class ClientService(
    IClientRepository repository,
    TimeProvider horloge,
    ILogger<ClientService> logger) : IClientService
{
    private static readonly ColonneCsv<Client>[] ColonnesExport =
    [
        new("Id", c => c.Id),
        new("Nom", c => c.Nom),
        new("Prénom", c => c.Prenom),
        new("Téléphone", c => c.Telephone),
        new("Email", c => c.Email),
        new("Adresse postale", c => c.AdressePostale),
        new("Client depuis le", c => DateOnly.FromDateTime(c.DateCreation))
    ];

    public async Task<IReadOnlyList<Client>> ListerAsync() => await repository.ListerAsync();

    public Task<Client?> ObtenirParIdAsync(int id) => repository.TrouverParIdAsync(id);

    public async Task<Client> AjouterAsync(ClientRequest requete)
    {
        var client = new Client { DateCreation = horloge.GetUtcNow().UtcDateTime };
        AppliquerRequete(client, requete);
        await repository.AjouterAsync(client);

        logger.LogInformation("Client {Id} ajouté", client.Id);
        return client;
    }

    public async Task<Client?> ModifierAsync(int id, ClientRequest requete)
    {
        var client = await repository.TrouverParIdAsync(id);
        if (client is null)
        {
            logger.LogWarning("Client {Id} introuvable", id);
            return null;
        }

        AppliquerRequete(client, requete);
        await repository.SauvegarderAsync();

        logger.LogInformation("Client {Id} modifié", id);
        return client;
    }

    public async Task<byte[]> ExporterCsvAsync()
    {
        var clients = await repository.ListerAsync();

        logger.LogInformation("Export CSV de {Nombre} clients", clients.Count);
        return ExportCsv.Generer(clients, ColonnesExport);
    }

    /// <summary>Recopie la saisie en supprimant les espaces superflus ; l'email est facultatif et stocké en minuscules.</summary>
    private static void AppliquerRequete(Client client, ClientRequest requete)
    {
        client.Nom = requete.Nom.Trim();
        client.Prenom = requete.Prenom.Trim();
        client.Telephone = requete.Telephone.Trim();
        client.Email = string.IsNullOrWhiteSpace(requete.Email) ? null : requete.Email.Trim().ToLowerInvariant();
        client.AdressePostale = requete.AdressePostale.Trim();
    }
}
