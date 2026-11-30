using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.RepairService.Options;
using RepairIT.RepairService.ServicesExternes;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace RepairIT.RepairService.Tests;

public class VerificateurReferencesHttpTests
{
    /// <summary>Remplace le réseau : répond à chaque requête HTTP selon la fonction fournie.</summary>
    private sealed class FauxServeur(Func<HttpRequestMessage, HttpResponseMessage> repondre) : HttpMessageHandler
    {
        public List<string> UrlsAppelees { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken annulation)
        {
            lock (UrlsAppelees)
            {
                UrlsAppelees.Add(requete.RequestUri!.ToString());
            }

            return Task.FromResult(repondre(requete));
        }
    }

    private static VerificateurReferencesHttp Creer(FauxServeur serveur) => new(
        new HttpClient(serveur),
        MsOptions.Create(new ServicesExternesOptions
        {
            Clients = "http://clients/",
            Catalogue = "http://catalogue",
            Utilisateurs = "http://utilisateurs"
        }),
        NullLogger<VerificateurReferencesHttp>.Instance);

    [Fact]
    public async Task TrouverReferenceInvalideAsync_ToutExiste_RetourneNullApresAvoirInterrogeLesTroisServices()
    {
        var serveur = new FauxServeur(_ => new HttpResponseMessage(HttpStatusCode.OK));

        var motif = await Creer(serveur).TrouverReferenceInvalideAsync(1, 2, 3);

        Assert.Null(motif);
        Assert.Equivalent(new[]
        {
            "http://clients/api/clients/1",
            "http://catalogue/api/ordinateurs/2",
            "http://utilisateurs/api/utilisateurs/3"
        }, serveur.UrlsAppelees);
    }

    [Fact]
    public async Task TrouverReferenceInvalideAsync_OrdinateurInconnu_LeSignale()
    {
        var serveur = new FauxServeur(requete => new HttpResponseMessage(
            requete.RequestUri!.Host == "catalogue" ? HttpStatusCode.NotFound : HttpStatusCode.OK));

        var motif = await Creer(serveur).TrouverReferenceInvalideAsync(1, 2, 3);

        Assert.Equal("Ordinateur 2 introuvable.", motif);
    }

    [Fact]
    public async Task TrouverReferenceInvalideAsync_ServiceInjoignable_SignaleLIndisponibilite()
    {
        var serveur = new FauxServeur(requete => requete.RequestUri!.Host == "clients"
            ? throw new HttpRequestException("Connexion refusée")
            : new HttpResponseMessage(HttpStatusCode.OK));

        var motif = await Creer(serveur).TrouverReferenceInvalideAsync(1, 2, 3);

        Assert.Equal("Client 1 : vérification impossible, service indisponible.", motif);
    }

    [Fact]
    public async Task TrouverReferenceInvalideAsync_ErreurServeur_SignaleLIndisponibilite()
    {
        var serveur = new FauxServeur(requete => new HttpResponseMessage(
            requete.RequestUri!.Host == "utilisateurs" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK));

        var motif = await Creer(serveur).TrouverReferenceInvalideAsync(1, 2, 3);

        Assert.Equal("Utilisateur 3 : vérification impossible, service indisponible.", motif);
    }
}
