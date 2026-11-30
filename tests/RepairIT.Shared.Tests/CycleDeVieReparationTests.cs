using RepairIT.Shared.Enums;
using RepairIT.Shared.Regles;

namespace RepairIT.Shared.Tests;

public class CycleDeVieReparationTests
{
    [Theory]
    [InlineData(StatutReparation.EnAttente, StatutReparation.Diagnostic)]
    [InlineData(StatutReparation.EnAttente, StatutReparation.Annule)]
    [InlineData(StatutReparation.Diagnostic, StatutReparation.Termine)]
    [InlineData(StatutReparation.EnCours, StatutReparation.Termine)]
    [InlineData(StatutReparation.Termine, StatutReparation.Livre)]
    public void PeutPasser_TransitionPrevue_EstAutorisee(StatutReparation actuel, StatutReparation suivant)
    {
        Assert.True(CycleDeVieReparation.PeutPasser(actuel, suivant));
    }

    [Theory]
    [InlineData(StatutReparation.EnAttente, StatutReparation.Livre)]
    [InlineData(StatutReparation.EnCours, StatutReparation.EnAttente)]
    [InlineData(StatutReparation.Termine, StatutReparation.Annule)]
    [InlineData(StatutReparation.Livre, StatutReparation.EnCours)]
    [InlineData(StatutReparation.Annule, StatutReparation.EnAttente)]
    [InlineData(StatutReparation.EnCours, StatutReparation.EnCours)]
    public void PeutPasser_TransitionNonPrevue_EstRefusee(StatutReparation actuel, StatutReparation suivant)
    {
        Assert.False(CycleDeVieReparation.PeutPasser(actuel, suivant));
    }

    [Theory]
    [InlineData(StatutReparation.EnAttente, false, false)]
    [InlineData(StatutReparation.EnCours, false, false)]
    [InlineData(StatutReparation.Termine, true, false)]
    [InlineData(StatutReparation.Livre, true, true)]
    [InlineData(StatutReparation.Annule, true, true)]
    public void EstClotureEtEstFinal_DependentDuStatut(StatutReparation statut, bool cloture, bool final)
    {
        Assert.Equal(cloture, CycleDeVieReparation.EstCloture(statut));
        Assert.Equal(final, CycleDeVieReparation.EstFinal(statut));
    }

    [Fact]
    public void Libelle_DonneUnTexteLisiblePourChaqueStatut()
    {
        Assert.Equal("En attente", StatutReparation.EnAttente.Libelle());
        Assert.Equal("Terminé", StatutReparation.Termine.Libelle());
        Assert.All(Enum.GetValues<StatutReparation>(), statut => Assert.False(string.IsNullOrWhiteSpace(statut.Libelle())));
    }
}
