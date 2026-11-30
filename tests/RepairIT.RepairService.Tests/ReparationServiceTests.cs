using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Repositories;
using RepairIT.RepairService.Services;
using RepairIT.RepairService.ServicesExternes;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Tests;

public class ReparationServiceTests
{
    private static readonly DateTimeOffset Maintenant = new(2026, 11, 30, 14, 0, 0, TimeSpan.Zero);

    private readonly Mock<IReparationRepository> reparations = new();
    private readonly Mock<ITypeReparationRepository> typesReparation = new();
    private readonly Mock<IVerificateurReferences> verificateurReferences = new();
    private readonly ReparationService service;

    public ReparationServiceTests()
    {
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(Maintenant);

        service = new ReparationService(
            reparations.Object,
            typesReparation.Object,
            verificateurReferences.Object,
            horloge.Object,
            NullLogger<ReparationService>.Instance);
    }

    private static EnregistrerReparationRequest Requete(decimal? montant = null) =>
        new(ClientId: 2, OrdinateurId: 3, UtilisateurId: 4, TypeReparationId: 5, Description: "  Écran fissuré  ", Montant: montant);

    private Reparation ReparationExistante(StatutReparation statut, DateTime? dateArchivage = null)
    {
        var reparation = ReparationFabrique.Creer(statut, id: 1, dateArchivage: dateArchivage);
        reparations.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(reparation);
        return reparation;
    }

    // ----- Enregistrement -----

    [Fact]
    public async Task EnregistrerAsync_ReferencesValides_CreeLaReparationEnAttenteAuTarifIndicatif()
    {
        typesReparation.Setup(t => t.TrouverParIdAsync(5)).ReturnsAsync(ReparationFabrique.Type(tarif: 149m, id: 5));

        var resultat = await service.EnregistrerAsync(Requete());

        Assert.Equal(IssueOperation.Succes, resultat.Issue);
        var reparation = resultat.Valeur!;
        Assert.Equal(StatutReparation.EnAttente, reparation.Statut);
        Assert.Equal(Maintenant.UtcDateTime, reparation.DateDepot);
        Assert.Equal(149m, reparation.Montant);
        Assert.Equal("Écran fissuré", reparation.Description);
        Assert.Equal((2, 3, 4), (reparation.ClientId, reparation.OrdinateurId, reparation.UtilisateurId));
        Assert.Null(reparation.DateCloture);
        reparations.Verify(r => r.AjouterAsync(reparation), Times.Once);
    }

    [Fact]
    public async Task EnregistrerAsync_MontantSaisi_RemplaceLeTarifIndicatif()
    {
        typesReparation.Setup(t => t.TrouverParIdAsync(5)).ReturnsAsync(ReparationFabrique.Type(tarif: 149m, id: 5));

        var resultat = await service.EnregistrerAsync(Requete(montant: 120m));

        Assert.Equal(120m, resultat.Valeur!.Montant);
    }

    [Fact]
    public async Task EnregistrerAsync_TypeInconnu_RetourneInvalideSansInterrogerLesAutresServices()
    {
        var resultat = await service.EnregistrerAsync(Requete());

        Assert.Equal(IssueOperation.Invalide, resultat.Issue);
        Assert.Contains("Type de réparation 5", resultat.Erreur);
        verificateurReferences.VerifyNoOtherCalls();
        reparations.Verify(r => r.AjouterAsync(It.IsAny<Reparation>()), Times.Never);
    }

    [Fact]
    public async Task EnregistrerAsync_ReferenceInvalide_RetourneInvalideAvecLeMotif()
    {
        typesReparation.Setup(t => t.TrouverParIdAsync(5)).ReturnsAsync(ReparationFabrique.Type(id: 5));
        verificateurReferences.Setup(v => v.TrouverReferenceInvalideAsync(2, 3, 4)).ReturnsAsync("Client 2 introuvable.");

        var resultat = await service.EnregistrerAsync(Requete());

        Assert.Equal(IssueOperation.Invalide, resultat.Issue);
        Assert.Equal("Client 2 introuvable.", resultat.Erreur);
        reparations.Verify(r => r.AjouterAsync(It.IsAny<Reparation>()), Times.Never);
    }

    // ----- Changement de statut -----

    [Fact]
    public async Task ChangerStatutAsync_TransitionAutorisee_ChangeLeStatutEtSauvegarde()
    {
        var reparation = ReparationExistante(StatutReparation.EnAttente);

        var resultat = await service.ChangerStatutAsync(1, StatutReparation.Diagnostic);

        Assert.Equal(IssueOperation.Succes, resultat.Issue);
        Assert.Equal(StatutReparation.Diagnostic, reparation.Statut);
        Assert.Null(reparation.DateCloture);
        reparations.Verify(r => r.SauvegarderAsync(), Times.Once);
    }

    [Fact]
    public async Task ChangerStatutAsync_Annulation_RenseigneLaDateDeCloture()
    {
        var reparation = ReparationExistante(StatutReparation.EnCours);

        await service.ChangerStatutAsync(1, StatutReparation.Annule);

        Assert.Equal(Maintenant.UtcDateTime, reparation.DateCloture);
    }

    [Fact]
    public async Task ChangerStatutAsync_Livraison_ConserveLaDateDeClotureInitiale()
    {
        var reparation = ReparationExistante(StatutReparation.Termine);
        var dateCloture = new DateTime(2026, 11, 25, 0, 0, 0, DateTimeKind.Utc);
        reparation.DateCloture = dateCloture;

        await service.ChangerStatutAsync(1, StatutReparation.Livre);

        Assert.Equal(StatutReparation.Livre, reparation.Statut);
        Assert.Equal(dateCloture, reparation.DateCloture);
    }

    [Fact]
    public async Task ChangerStatutAsync_TransitionInterdite_RetourneConflitSansSauvegarder()
    {
        var reparation = ReparationExistante(StatutReparation.Livre);

        var resultat = await service.ChangerStatutAsync(1, StatutReparation.EnCours);

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        Assert.Equal("Une réparation « Livré » ne peut pas passer à « En cours ».", resultat.Erreur);
        Assert.Equal(StatutReparation.Livre, reparation.Statut);
        reparations.Verify(r => r.SauvegarderAsync(), Times.Never);
    }

    [Fact]
    public async Task ChangerStatutAsync_ReparationInexistante_RetourneIntrouvable()
    {
        var resultat = await service.ChangerStatutAsync(404, StatutReparation.EnCours);

        Assert.Equal(IssueOperation.Introuvable, resultat.Issue);
    }

    [Fact]
    public async Task ChangerStatutAsync_ReparationArchivee_RetourneConflit()
    {
        ReparationExistante(StatutReparation.Termine, dateArchivage: ReparationFabrique.DateDepot);

        var resultat = await service.ChangerStatutAsync(1, StatutReparation.Livre);

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        Assert.Contains("archivée", resultat.Erreur);
    }

    // ----- Clôture -----

    [Fact]
    public async Task CloturerAsync_ReparationEnCours_PasseATermineAvecDateEtMontantFinal()
    {
        var reparation = ReparationExistante(StatutReparation.EnCours);

        var resultat = await service.CloturerAsync(1, montantFinal: 135m);

        Assert.Equal(IssueOperation.Succes, resultat.Issue);
        Assert.Equal(StatutReparation.Termine, reparation.Statut);
        Assert.Equal(Maintenant.UtcDateTime, reparation.DateCloture);
        Assert.Equal(135m, reparation.Montant);
        reparations.Verify(r => r.SauvegarderAsync(), Times.Once);
    }

    [Fact]
    public async Task CloturerAsync_SansMontantFinal_ConserveLeMontantEstime()
    {
        var reparation = ReparationExistante(StatutReparation.Diagnostic);

        await service.CloturerAsync(1, montantFinal: null);

        Assert.Equal(100m, reparation.Montant);
    }

    [Fact]
    public async Task CloturerAsync_ReparationEnAttente_RetourneConflitSansChangerLeMontant()
    {
        var reparation = ReparationExistante(StatutReparation.EnAttente);

        var resultat = await service.CloturerAsync(1, montantFinal: 10m);

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        Assert.Equal(100m, reparation.Montant);
        Assert.Null(reparation.DateCloture);
    }

    [Fact]
    public async Task CloturerAsync_ReparationDejaCloturee_RetourneConflitExplicite()
    {
        ReparationExistante(StatutReparation.Termine);

        var resultat = await service.CloturerAsync(1, montantFinal: 10m);

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        Assert.Equal("Cette réparation est déjà clôturée.", resultat.Erreur);
    }

    // ----- Archivage -----

    [Theory]
    [InlineData(StatutReparation.Livre)]
    [InlineData(StatutReparation.Annule)]
    public async Task ArchiverAsync_ReparationLivreeOuAnnulee_RenseigneLaDateDArchivage(StatutReparation statut)
    {
        var reparation = ReparationExistante(statut);

        var resultat = await service.ArchiverAsync(1);

        Assert.Equal(IssueOperation.Succes, resultat.Issue);
        Assert.True(reparation.EstArchivee);
        Assert.Equal(Maintenant.UtcDateTime, reparation.DateArchivage);
    }

    [Theory]
    [InlineData(StatutReparation.EnAttente)]
    [InlineData(StatutReparation.Termine)]
    public async Task ArchiverAsync_ReparationNonFinalisee_RetourneConflit(StatutReparation statut)
    {
        var reparation = ReparationExistante(statut);

        var resultat = await service.ArchiverAsync(1);

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
        Assert.False(reparation.EstArchivee);
    }

    [Fact]
    public async Task ArchiverAsync_DejaArchivee_RetourneConflit()
    {
        ReparationExistante(StatutReparation.Livre, dateArchivage: ReparationFabrique.DateDepot);

        var resultat = await service.ArchiverAsync(1);

        Assert.Equal(IssueOperation.Conflit, resultat.Issue);
    }

    // ----- Consultation -----

    [Fact]
    public async Task ListerAsync_TransmetLeFiltreAuRepository()
    {
        var filtre = new FiltreReparations(StatutReparation.EnCours, ClientId: 2);
        reparations.Setup(r => r.ListerAsync(filtre)).ReturnsAsync([ReparationFabrique.Creer()]);

        Assert.Single(await service.ListerAsync(filtre));
    }

    [Fact]
    public async Task ObtenirParIdAsync_DelegueAuRepository()
    {
        var reparation = ReparationExistante(StatutReparation.EnCours);

        Assert.Same(reparation, await service.ObtenirParIdAsync(1));
    }
}
