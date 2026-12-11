using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.Options;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.ServicesExternes;

/// <summary>Implémentation HTTP : GET /api/clients|utilisateurs|ordinateurs/{id} et PUT /api/ordinateurs/{id}.</summary>
public class ReferentielsExternesHttp(
    HttpClient http,
    IOptions<ServicesExternesOptions> options,
    ILogger<ReferentielsExternesHttp> logger) : IReferentielsExternes
{
    private ServicesExternesOptions Services => options.Value;

    public async Task<string?> TrouverReferenceInvalideAsync(int clientId, int utilisateurId)
    {
        // Les deux vérifications sont indépendantes : elles partent en parallèle.
        var motifs = await Task.WhenAll(
            VerifierExistenceAsync("Client", Url(Services.Clients, "api/clients", clientId)),
            VerifierExistenceAsync("Vendeur", Url(Services.Utilisateurs, "api/utilisateurs", utilisateurId)));

        return motifs.FirstOrDefault(motif => motif is not null);
    }

    public async Task<OrdinateurConsulte> ObtenirOrdinateurAsync(int ordinateurId)
    {
        var url = Url(Services.Catalogue, "api/ordinateurs", ordinateurId);
        try
        {
            using var reponse = await http.GetAsync(url);
            if (reponse.StatusCode == HttpStatusCode.NotFound)
            {
                return new OrdinateurConsulte(null, $"Ordinateur {ordinateurId} introuvable.");
            }

            if (reponse.IsSuccessStatusCode && await reponse.Content.ReadFromJsonAsync<Ordinateur>() is { } ordinateur)
            {
                return new OrdinateurConsulte(ordinateur);
            }

            logger.LogWarning("Réponse inattendue {Code} de {Url}", (int)reponse.StatusCode, url);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(exception, "Service injoignable : {Url}", url);
        }

        return new OrdinateurConsulte(null, Indisponible("Ordinateur", ordinateurId));
    }

    public async Task<string?> RetirerDuStockAsync(Ordinateur ordinateur, int quantite)
    {
        // Copie de l'ordinateur lu dans le catalogue, avec le stock diminué : l'API Catalogue attend la fiche complète.
        var miseAJour = new Ordinateur { Id = ordinateur.Id, DateAjout = ordinateur.DateAjout };
        miseAJour.MettreAJourDepuis(ordinateur);
        miseAJour.Stock -= quantite;

        var url = Url(Services.Catalogue, "api/ordinateurs", ordinateur.Id);
        try
        {
            using var reponse = await http.PutAsJsonAsync(url, miseAJour);
            if (reponse.IsSuccessStatusCode)
            {
                return null;
            }

            logger.LogWarning("Mise à jour du stock refusée ({Code}) par {Url}", (int)reponse.StatusCode, url);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(exception, "Service injoignable : {Url}", url);
        }

        return $"Ordinateur {ordinateur.Id} : mise à jour du stock impossible, vente annulée.";
    }

    private async Task<string?> VerifierExistenceAsync(string ressource, string url)
    {
        var id = url[(url.LastIndexOf('/') + 1)..];
        try
        {
            using var reponse = await http.GetAsync(url);
            if (reponse.IsSuccessStatusCode)
            {
                return null;
            }

            if (reponse.StatusCode == HttpStatusCode.NotFound)
            {
                return $"{ressource} {id} introuvable.";
            }

            logger.LogWarning("Réponse inattendue {Code} de {Url}", (int)reponse.StatusCode, url);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            // TaskCanceledException : le délai maximal configuré est dépassé.
            logger.LogWarning(exception, "Service injoignable : {Url}", url);
        }

        return Indisponible(ressource, id);
    }

    private static string Url(string adresseService, string route, int id) => $"{adresseService.TrimEnd('/')}/{route}/{id}";

    private static string Indisponible(string ressource, object id) => $"{ressource} {id} : vérification impossible, service indisponible.";
}
