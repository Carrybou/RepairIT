using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Repositories;
using RepairIT.SalesService.Services;
using RepairIT.SalesService.ServicesExternes;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.SalesService.Tests;

public class VenteServiceTests
{
    private static readonly DateTimeOffset Maintenant = new(2026, 12, 15, 10, 30, 0, TimeSpan.Zero);

    private readonly Mock<IVenteRepository> ventes = new();
    private readonly Mock<IReferentielsExternes> referentiels = new();
    private readonly VenteService service;
    private readonly EnregistrerVenteRequest requete = new(ClientId: 1, OrdinateurId: 3, UtilisateurId: 2, Quantite: 2);

    public VenteServiceTests()
    {
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(Maintenant);
        service = new VenteService(ventes.Object, referentiels.Object, horloge.Object, NullLogger<VenteService>.Instance);
    }

    private Ordinateur OrdinateurDisponible(int stock = 5)
    {
        var ordinateur = VenteFabrique.Ordinateur(id: 3, prix: 1290m, stock: stock);
        referentiels.Setup(r => r.ObtenirOrdinateurAsync(3)).ReturnsAsync(new OrdinateurConsulte(ordinateur));
        return ordinateur;
    }

    [Fact]
    public async Task EnregistrerAsync_VenteValide_EnregistreAuPrixDuCatalogueEtRetireDuStock()
    {
        var ordinateur = OrdinateurDisponible();

        var resultat = await service.EnregistrerAsync(requete);

        Assert.Equal(IssueOperation.Succes, resultat.Issue);
        var vente = resultat.Valeur!;
        Assert.Equal(1290m, vente.PrixUnitaire);
        Assert.Equal(2580m, vente.Montant);
        Assert.Equal(2, vente.Quantite);
        Assert.Equal("ThinkPad T14", vente.NomOrdinateur);
        Assert.Equal(Maintenant.UtcDateTime, vente.DateVente);
        Assert.Equal((1, 2, 3), (vente.ClientId, vente.UtilisateurId, vente.OrdinateurId));
        referentiels.Verify(r => r.RetirerDuStockAsync(ordinateur, 2), Times.Once);
        ventes.Verify(v => v.AjouterAsync(vente), Times.Once);
    }

    [Fact]
    public async Task EnregistrerAsync_ClientInconnu_RefuseSansToucherAuStock()
    {
        OrdinateurDisponible();
        referentiels.Setup(r => r.TrouverReferenceInvalideAsync(1, 2)).ReturnsAsync("Client 1 introuvable.");

        var resultat = await service.EnregistrerAsync(requete);

        Assert.Equal(IssueOperation.Invalide, resultat.Issue);
        Assert.Equal("Client 1 introuvable.", resultat.Erreur);
        referentiels.Verify(r => r.RetirerDuStockAsync(It.IsAny<Ordinateur>(), It.IsAny<int>()), Times.Never);
        ventes.Verify(v => v.AjouterAsync(It.IsAny<Vente>()), Times.Never);
    }

    [Fact]
    public async Task EnregistrerAsync_OrdinateurIntrouvable_Refuse()
    {
        referentiels.Setup(r => r.ObtenirOrdinateurAsync(3)).ReturnsAsync(new OrdinateurConsulte(null, "Ordinateur 3 introuvable."));

        var resultat = await service.EnregistrerAsync(requete);

        Assert.Equal(IssueOperation.Invalide, resultat.Issue);
        Assert.Equal("Ordinateur 3 introuvable.", resultat.Erreur);
        ventes.Verify(v => v.AjouterAsync(It.IsAny<Vente>()), Times.Never);
    }

    [Fact]
    public async Task EnregistrerAsync_StockInsuffisant_RetourneUnConflit()
    {
        OrdinateurDisponible(stock: 1);

        var resultat = await service.EnregistrerAsync(requete);

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        Assert.Contains("Stock insuffisant", resultat.Erreur);
        referentiels.Verify(r => r.RetirerDuStockAsync(It.IsAny<Ordinateur>(), It.IsAny<int>()), Times.Never);
        ventes.Verify(v => v.AjouterAsync(It.IsAny<Vente>()), Times.Never);
    }

    [Fact]
    public async Task EnregistrerAsync_StockNonMisAJour_NEnregistreAucuneVente()
    {
        var ordinateur = OrdinateurDisponible();
        referentiels.Setup(r => r.RetirerDuStockAsync(ordinateur, 2)).ReturnsAsync("mise à jour du stock impossible");

        var resultat = await service.EnregistrerAsync(requete);

        Assert.Equal(IssueOperation.Invalide, resultat.Issue);
        ventes.Verify(v => v.AjouterAsync(It.IsAny<Vente>()), Times.Never);
    }

    [Fact]
    public async Task ListerAsync_EtObtenirParIdAsync_DeleguentAuRepository()
    {
        var filtre = new FiltreVentes { ClientId = 4 };
        var vente = VenteFabrique.Creer(Maintenant.UtcDateTime, id: 7);
        ventes.Setup(v => v.ListerAsync(filtre, null)).ReturnsAsync([vente]);
        ventes.Setup(v => v.TrouverParIdAsync(7)).ReturnsAsync(vente);

        Assert.Same(vente, Assert.Single(await service.ListerAsync(filtre)));
        Assert.Same(vente, await service.ObtenirParIdAsync(7));
    }
}
