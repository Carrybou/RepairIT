using RepairIT.Shared.Models;

namespace RepairIT.Shared.Statistiques;

/// <summary>Vue d'ensemble de l'activité commerciale, prête à être affichée par le front.</summary>
public record TableauDeBord(
    decimal ChiffreAffairesMoisEnCours,
    ChiffreAffaires ChiffreAffairesDouzeDerniersMois,
    StatistiquesVentes Statistiques,
    IReadOnlyList<ProduitVendu> TopProduits,
    IReadOnlyList<Vente> DernieresVentes);
