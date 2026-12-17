using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.SalesService.Options;
using RepairIT.SalesService.ServicesExternes;
using RepairIT.Shared.Models;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace RepairIT.SalesService.Tests;

public class ReferentielsExternesHttpTests
{
    /// <summary>Remplace le réseau : répond à chaque requête HTTP selon la fonction fournie et garde les requêtes reçues.</summary>
    private sealed class FauxServeur(Func<HttpRequestMessage, HttpResponseMessage> repondre) : HttpMessageHandler
    {
        public List<string> Appels { get; } = [];

        public Ordinateur? OrdinateurRecu { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken annulation)
        {
            lock (Appels)
            {
                Appels.Add($"{requete.Method} {requete.RequestUri}");
            }

            if (requete.Content is not null)
            {
                OrdinateurRecu = await requete.Content.ReadFromJsonAsync<Ordinateur>(annulation);
            }

            return repondre(requete);
        }
    }

    private static ReferentielsExternesHttp Creer(FauxServeur serveur) => new(
        new HttpClient(serveur),
        MsOptions.Create(new ServicesExternesOptions
        {
            Clients = "http://clients/",
            Catalogue = "http://catalogue",
            Utilisateurs = "http://utilisateurs"
        }),
        NullLogger<ReferentielsExternesHttp>.Instance);

    [Fact]
    public async Task TrouverReferenceInvalideAsync_ClientEtVendeurExistent_RetourneNull()
    {
        var serveur = new FauxServeur(_ => new HttpResponseMessage(HttpStatusCode.OK));

        var motif = await Creer(serveur).TrouverReferenceInvalideAsync(1, 2);

        Assert.Null(motif);
        Assert.Equivalent(new[] { "GET http://clients/api/clients/1", "GET http://utilisateurs/api/utilisateurs/2" }, serveur.Appels);
    }

    [Theory]
    [InlineData("clients", HttpStatusCode.NotFound, "Client 1 introuvable.")]
    [InlineData("utilisateurs", HttpStatusCode.NotFound, "Vendeur 2 introuvable.")]
    [InlineData("utilisateurs", HttpStatusCode.InternalServerError, "Vendeur 2 : vérification impossible, service indisponible.")]
    public async Task TrouverReferenceInvalideAsync_ReferenceEnErreur_LeSignale(string hote, HttpStatusCode code, string attendu)
    {
        var serveur = new FauxServeur(requete => new HttpResponseMessage(requete.RequestUri!.Host == hote ? code : HttpStatusCode.OK));

        Assert.Equal(attendu, await Creer(serveur).TrouverReferenceInvalideAsync(1, 2));
    }

    [Fact]
    public async Task TrouverReferenceInvalideAsync_ServiceInjoignable_SignaleLIndisponibilite()
    {
        var serveur = new FauxServeur(requete => requete.RequestUri!.Host == "clients"
            ? throw new HttpRequestException("Connexion refusée")
            : new HttpResponseMessage(HttpStatusCode.OK));

        Assert.Equal("Client 1 : vérification impossible, service indisponible.", await Creer(serveur).TrouverReferenceInvalideAsync(1, 2));
    }

    [Fact]
    public async Task ObtenirOrdinateurAsync_Existant_LitLaFicheDuCatalogue()
    {
        var serveur = new FauxServeur(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(VenteFabrique.Ordinateur(id: 3, prix: 1290m, stock: 6))
        });

        var (ordinateur, erreur) = await Creer(serveur).ObtenirOrdinateurAsync(3);

        Assert.Null(erreur);
        Assert.Equal((3, 1290m, 6), (ordinateur!.Id, ordinateur.Prix, ordinateur.Stock));
        Assert.Equal("GET http://catalogue/api/ordinateurs/3", Assert.Single(serveur.Appels));
    }

    [Fact]
    public async Task ObtenirOrdinateurAsync_Inconnu_LeSignale()
    {
        var serveur = new FauxServeur(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

        var (ordinateur, erreur) = await Creer(serveur).ObtenirOrdinateurAsync(3);

        Assert.Null(ordinateur);
        Assert.Equal("Ordinateur 3 introuvable.", erreur);
    }

    [Fact]
    public async Task ObtenirOrdinateurAsync_CatalogueIndisponible_LeSignale()
    {
        var erreurServeur = new FauxServeur(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        var delaiDepasse = new FauxServeur(_ => throw new TaskCanceledException());

        Assert.Equal("Ordinateur 3 : vérification impossible, service indisponible.", (await Creer(erreurServeur).ObtenirOrdinateurAsync(3)).Erreur);
        Assert.Equal("Ordinateur 3 : vérification impossible, service indisponible.", (await Creer(delaiDepasse).ObtenirOrdinateurAsync(3)).Erreur);
    }

    [Fact]
    public async Task RetirerDuStockAsync_EnvoieLaFicheAvecLeStockDiminue()
    {
        var serveur = new FauxServeur(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var ordinateur = VenteFabrique.Ordinateur(id: 3, stock: 6);

        var erreur = await Creer(serveur).RetirerDuStockAsync(ordinateur, 2);

        Assert.Null(erreur);
        Assert.Equal("PUT http://catalogue/api/ordinateurs/3", Assert.Single(serveur.Appels));
        Assert.Equal(4, serveur.OrdinateurRecu!.Stock);
        Assert.Equal(ordinateur.Nom, serveur.OrdinateurRecu.Nom);
        Assert.Equal(6, ordinateur.Stock); // la fiche lue n'est pas modifiée
    }

    [Fact]
    public async Task RetirerDuStockAsync_RefusOuServiceInjoignable_RetourneLeMotif()
    {
        var refus = new FauxServeur(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        var injoignable = new FauxServeur(_ => throw new HttpRequestException("Connexion refusée"));
        var ordinateur = VenteFabrique.Ordinateur(id: 3);

        Assert.Equal("Ordinateur 3 : mise à jour du stock impossible, vente annulée.", await Creer(refus).RetirerDuStockAsync(ordinateur, 1));
        Assert.NotNull(await Creer(injoignable).RetirerDuStockAsync(ordinateur, 1));
    }
}
