namespace RepairIT.Shared.Statistiques;

/// <summary>Résultats d'un vendeur sur la période.</summary>
public record VentesParVendeur(int UtilisateurId, int NombreVentes, decimal ChiffreAffaires);

/// <summary>Indicateurs de ventes sur une période.</summary>
public record StatistiquesVentes(
    int NombreVentes,
    int QuantiteVendue,
    decimal ChiffreAffaires,
    decimal PanierMoyen,
    int NombreClients,
    IReadOnlyList<VentesParVendeur> ParVendeur);
