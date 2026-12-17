namespace RepairIT.Shared.Statistiques;

/// <summary>Chiffre d'affaires d'un mois donné.</summary>
public record ChiffreAffairesMensuel(int Annee, int Mois, int NombreVentes, decimal Montant);

/// <summary>Chiffre d'affaires d'une période : total et détail mois par mois (du plus ancien au plus récent).</summary>
public record ChiffreAffaires(decimal Total, int NombreVentes, IReadOnlyList<ChiffreAffairesMensuel> ParMois);
