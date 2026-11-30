using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Requests;

/// <summary>Données saisies pour ajouter ou modifier un client.</summary>
public record ClientRequest(
    [Required, StringLength(50)] string Nom,
    [Required, StringLength(50)] string Prenom,
    [Required, Phone, StringLength(20)] string Telephone,
    [EmailAddress, StringLength(150)] string? Email,
    [Required, StringLength(250)] string AdressePostale);
