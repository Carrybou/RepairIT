using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Services;

/// <summary>Gestion des types de réparation proposés par l'atelier (fonction réservée à l'administrateur).</summary>
public interface ITypeReparationService
{
    Task<IReadOnlyList<TypeReparation>> ListerAsync();

    Task<TypeReparation?> ObtenirParIdAsync(int id);

    /// <summary>Refuse (Conflit) un libellé déjà utilisé.</summary>
    Task<ResultatOperation<TypeReparation>> AjouterAsync(TypeReparationRequest requete);

    Task<ResultatOperation<TypeReparation>> ModifierAsync(int id, TypeReparationRequest requete);
}
