namespace RepairIT.Shared.Statistiques;

/// <summary>Ligne du classement des produits les plus vendus.</summary>
public record ProduitVendu(int OrdinateurId, string NomOrdinateur, int QuantiteVendue, decimal ChiffreAffaires);
