using RepairIT.Shared.Models;
using RepairIT.UserService.Repositories;

namespace RepairIT.UserService.Tests;

public class UtilisateurRepositoryTests : BaseDeTestEnMemoire
{
    private readonly UtilisateurRepository repository;

    public UtilisateurRepositoryTests()
    {
        repository = new UtilisateurRepository(Contexte);
    }

    private static Utilisateur Creer(string nom, string email) =>
        new() { Nom = nom, Prenom = "Test", Email = email, UserKeycloak = "non-associe" };

    [Fact]
    public async Task ListerAsync_RetourneLesUtilisateursTriesParNom()
    {
        await repository.AjouterAsync(Creer("Zola", "z@repairit.fr"));
        await repository.AjouterAsync(Creer("Albert", "a@repairit.fr"));

        var utilisateurs = await repository.ListerAsync();

        Assert.Equal(["Albert", "Zola"], utilisateurs.Select(u => u.Nom));
    }

    [Fact]
    public async Task EmailExisteAsync_DetecteUnEmailDejaEnregistre()
    {
        await repository.AjouterAsync(Creer("Martin", "alice@repairit.fr"));

        Assert.True(await repository.EmailExisteAsync("alice@repairit.fr"));
        Assert.False(await repository.EmailExisteAsync("bob@repairit.fr"));
    }

    [Fact]
    public async Task TrouverParIdAsync_RetourneLUtilisateurAjoute()
    {
        var utilisateur = Creer("Martin", "alice@repairit.fr");
        await repository.AjouterAsync(utilisateur);

        var trouve = await repository.TrouverParIdAsync(utilisateur.Id);

        Assert.Equal("alice@repairit.fr", trouve?.Email);
    }
}
