using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Requests;

/// <summary>Vente d'un ordinateur du catalogue : le prix appliqué est celui du catalogue au moment de la vente.</summary>
public record EnregistrerVenteRequest(
    [Range(1, int.MaxValue)] int ClientId,
    [Range(1, int.MaxValue)] int OrdinateurId,
    [Range(1, int.MaxValue)] int UtilisateurId,
    [Range(1, 1_000)] int Quantite = 1);
