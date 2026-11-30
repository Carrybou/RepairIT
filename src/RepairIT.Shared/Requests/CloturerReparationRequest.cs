using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Requests;

/// <summary>Clôture d'une réparation. Sans montant final, le montant estimé au dépôt est conservé.</summary>
public record CloturerReparationRequest([Range(0, 100_000)] decimal? MontantFinal);
