using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.Shared.Enums;
using RepairIT.UserService.Data;
using RepairIT.UserService.Options;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace RepairIT.UserService.Tests;

public class UserDbInitializerTests : BaseDeTestEnMemoire
{
    [Fact]
    public async Task InsererDonneesDeDemonstrationAsync_BaseVide_Cree1AdministrateurEt4GestionnairesUneSeuleFois()
    {
        var initializer = new UserDbInitializer(
            Contexte,
            MsOptions.Create(new UtilisateurOptions { UserKeycloakParDefaut = "non-associe" }),
            NullLogger<UserDbInitializer>.Instance);

        await initializer.InsererDonneesDeDemonstrationAsync();
        await initializer.InsererDonneesDeDemonstrationAsync();

        var utilisateurs = await Contexte.Utilisateurs.ToListAsync();
        Assert.Equal(5, utilisateurs.Count);
        Assert.Single(utilisateurs, u => u.Role == RoleUtilisateur.Administrateur);
        Assert.All(utilisateurs, u => Assert.Equal("non-associe", u.UserKeycloak));
    }
}
