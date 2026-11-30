using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

/// <summary>
/// Intervention de l'atelier sur l'ordinateur d'un client. Le client, l'ordinateur et l'utilisateur appartiennent
/// à d'autres microservices : la réparation ne conserve que leurs identifiants.
/// </summary>
public class Reparation
{
    public int Id { get; set; }

    public DateTime DateDepot { get; set; }

    public DateTime? DateCloture { get; set; }

    public DateTime? DateArchivage { get; set; }

    public StatutReparation Statut { get; set; }

    [Range(0, 100_000)]
    public decimal Montant { get; set; }

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public int ClientId { get; set; }

    public int OrdinateurId { get; set; }

    public int UtilisateurId { get; set; }

    public int TypeReparationId { get; set; }

    public TypeReparation? TypeReparation { get; set; }

    public bool EstArchivee => DateArchivage is not null;
}
