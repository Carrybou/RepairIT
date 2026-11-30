using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Requests;

/// <summary>Dépôt d'un ordinateur à l'atelier. Sans montant saisi, le tarif indicatif du type de réparation s'applique.</summary>
public record EnregistrerReparationRequest(
    [Range(1, int.MaxValue)] int ClientId,
    [Range(1, int.MaxValue)] int OrdinateurId,
    [Range(1, int.MaxValue)] int UtilisateurId,
    [Range(1, int.MaxValue)] int TypeReparationId,
    [StringLength(500)] string? Description = null,
    [Range(0, 100_000)] decimal? Montant = null);
