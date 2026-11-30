using System.Net;
using Microsoft.Extensions.Options;
using RepairIT.RepairService.Options;

namespace RepairIT.RepairService.ServicesExternes;

/// <summary>Interroge en parallèle les API Clients, Catalogue et Utilisateurs (GET /api/…/{id}).</summary>
public class VerificateurReferencesHttp(
    HttpClient http,
    IOptions<ServicesExternesOptions> options,
    ILogger<VerificateurReferencesHttp> logger) : IVerificateurReferences
{
    public async Task<string?> TrouverReferenceInvalideAsync(int clientId, int ordinateurId, int utilisateurId)
    {
        var services = options.Value;

        var motifs = await Task.WhenAll(
            VerifierAsync("Client", clientId, services.Clients, "api/clients"),
            VerifierAsync("Ordinateur", ordinateurId, services.Catalogue, "api/ordinateurs"),
            VerifierAsync("Utilisateur", utilisateurId, services.Utilisateurs, "api/utilisateurs"));

        return motifs.FirstOrDefault(motif => motif is not null);
    }

    private async Task<string?> VerifierAsync(string ressource, int id, string adresseService, string route)
    {
        var url = $"{adresseService.TrimEnd('/')}/{route}/{id}";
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

        return $"{ressource} {id} : vérification impossible, service indisponible.";
    }
}
