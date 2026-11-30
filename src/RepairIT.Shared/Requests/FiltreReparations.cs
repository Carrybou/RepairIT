using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Requests;

/// <summary>Critères de recherche des réparations (paramètres de l'URL). Les réparations archivées sont masquées par défaut.</summary>
public record FiltreReparations(StatutReparation? Statut = null, int? ClientId = null, bool InclureArchivees = false);
