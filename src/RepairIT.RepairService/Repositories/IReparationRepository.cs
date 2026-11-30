using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Repositories;

/// <summary>Accès aux données des réparations (isolé du métier pour pouvoir le simuler dans les tests).</summary>
public interface IReparationRepository
{
    /// <summary>Réparations correspondant au filtre, les plus récentes en premier, avec leur type.</summary>
    Task<List<Reparation>> ListerAsync(FiltreReparations filtre);

    Task<Reparation?> TrouverParIdAsync(int id);

    Task AjouterAsync(Reparation reparation);

    Task SauvegarderAsync();
}
