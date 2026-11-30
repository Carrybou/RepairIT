using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Repositories;

public class ReparationRepository(RepairDbContext context) : IReparationRepository
{
    public Task<List<Reparation>> ListerAsync(FiltreReparations filtre)
    {
        // La requête LINQ est composée selon les critères renseignés, puis traduite en un seul SELECT SQL.
        IQueryable<Reparation> requete = context.Reparations.AsNoTracking().Include(r => r.TypeReparation);

        if (!filtre.InclureArchivees)
        {
            requete = requete.Where(r => r.DateArchivage == null);
        }

        if (filtre.Statut is { } statut)
        {
            requete = requete.Where(r => r.Statut == statut);
        }

        if (filtre.ClientId is { } clientId)
        {
            requete = requete.Where(r => r.ClientId == clientId);
        }

        return requete.OrderByDescending(r => r.DateDepot).ThenByDescending(r => r.Id).ToListAsync();
    }

    public Task<Reparation?> TrouverParIdAsync(int id) =>
        context.Reparations.Include(r => r.TypeReparation).FirstOrDefaultAsync(r => r.Id == id);

    public async Task AjouterAsync(Reparation reparation)
    {
        context.Reparations.Add(reparation);
        await context.SaveChangesAsync();
    }

    public Task SauvegarderAsync() => context.SaveChangesAsync();
}
