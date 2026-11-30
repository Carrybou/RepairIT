using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Models;

/// <summary>Prestation proposée par l'atelier (diagnostic, changement d'écran…), gérée par l'administrateur.</summary>
public class TypeReparation
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Libelle { get; set; } = string.Empty;

    /// <summary>Prix proposé par défaut lors de l'enregistrement d'une réparation de ce type.</summary>
    [Range(0, 10_000)]
    public decimal TarifIndicatif { get; set; }
}
