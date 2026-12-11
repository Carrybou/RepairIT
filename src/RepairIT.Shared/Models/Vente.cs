using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Models;

/// <summary>
/// Vente d'un ordinateur du catalogue à un client. Le client, l'ordinateur et le vendeur appartiennent à d'autres
/// microservices : la vente conserve leurs identifiants, ainsi que le nom et le prix de l'ordinateur au moment de la
/// vente (un changement de prix ultérieur dans le catalogue ne modifie pas l'historique).
/// </summary>
public class Vente
{
    public int Id { get; set; }

    public DateTime DateVente { get; set; }

    [Range(1, 1_000)]
    public int Quantite { get; set; }

    [Range(0, 100_000)]
    public decimal PrixUnitaire { get; set; }

    /// <summary>Montant total encaissé : prix unitaire × quantité.</summary>
    [Range(0, 100_000_000)]
    public decimal Montant { get; set; }

    public int ClientId { get; set; }

    public int UtilisateurId { get; set; }

    public int OrdinateurId { get; set; }

    [StringLength(100)]
    public string NomOrdinateur { get; set; } = string.Empty;
}
