using RepairIT.Shared.Models;

namespace RepairIT.UserService.Tests;

public class UserDbContextTests : BaseDeTestEnMemoire
{
    // La base en mémoire n'applique pas les index : on vérifie que le modèle (donc la migration PostgreSQL) déclare l'unicité.
    [Fact]
    public void Modele_DeclareLEmailCommeUnique()
    {
        var utilisateur = Contexte.Model.FindEntityType(typeof(Utilisateur))!;

        var indexEmail = Assert.Single(utilisateur.GetIndexes(), index => index.Properties.Any(p => p.Name == nameof(Utilisateur.Email)));
        Assert.True(indexEmail.IsUnique);
    }
}
