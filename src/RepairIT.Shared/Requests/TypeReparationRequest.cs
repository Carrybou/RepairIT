using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Requests;

public record TypeReparationRequest(
    [Required, StringLength(60)] string Libelle,
    [Range(0, 10_000)] decimal TarifIndicatif);
