using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Repositories;

/// <summary>Accès aux données des types de réparation.</summary>
public interface ITypeReparationRepository
{
    Task<List<TypeReparation>> ListerAsync();

    Task<TypeReparation?> TrouverParIdAsync(int id);

    /// <summary>Indique si un autre type (d'identifiant différent de <paramref name="idExclu"/>) porte déjà ce libellé, sans tenir compte de la casse.</summary>
    Task<bool> LibelleExisteAsync(string libelle, int idExclu);

    Task AjouterAsync(TypeReparation typeReparation);

    Task SauvegarderAsync();
}
