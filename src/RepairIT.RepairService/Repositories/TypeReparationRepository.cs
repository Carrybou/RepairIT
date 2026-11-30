using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Repositories;

public class TypeReparationRepository(RepairDbContext context) : ITypeReparationRepository
{
    public Task<List<TypeReparation>> ListerAsync() =>
        context.TypesReparation.AsNoTracking().OrderBy(t => t.Libelle).ToListAsync();

    public Task<TypeReparation?> TrouverParIdAsync(int id) =>
        context.TypesReparation.FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> LibelleExisteAsync(string libelle, int idExclu) =>
        context.TypesReparation.AnyAsync(t => t.Id != idExclu && t.Libelle.ToLower() == libelle.ToLower());

    public async Task AjouterAsync(TypeReparation typeReparation)
    {
        context.TypesReparation.Add(typeReparation);
        await context.SaveChangesAsync();
    }

    public Task SauvegarderAsync() => context.SaveChangesAsync();
}
