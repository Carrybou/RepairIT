using RepairIT.RepairService.Repositories;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Services;

public class TypeReparationService(
    ITypeReparationRepository repository,
    ILogger<TypeReparationService> logger) : ITypeReparationService
{
    public async Task<IReadOnlyList<TypeReparation>> ListerAsync() => await repository.ListerAsync();

    public Task<TypeReparation?> ObtenirParIdAsync(int id) => repository.TrouverParIdAsync(id);

    public async Task<ResultatOperation<TypeReparation>> AjouterAsync(TypeReparationRequest requete)
    {
        var libelle = requete.Libelle.Trim();
        if (await repository.LibelleExisteAsync(libelle, idExclu: 0))
        {
            return LibelleDejaUtilise(libelle);
        }

        var typeReparation = new TypeReparation { Libelle = libelle, TarifIndicatif = requete.TarifIndicatif };
        await repository.AjouterAsync(typeReparation);

        logger.LogInformation("Type de réparation {Id} ajouté : {Libelle}", typeReparation.Id, libelle);
        return ResultatOperation<TypeReparation>.Succes(typeReparation);
    }

    public async Task<ResultatOperation<TypeReparation>> ModifierAsync(int id, TypeReparationRequest requete)
    {
        var typeReparation = await repository.TrouverParIdAsync(id);
        if (typeReparation is null)
        {
            logger.LogWarning("Type de réparation {Id} introuvable", id);
            return ResultatOperation<TypeReparation>.Introuvable();
        }

        var libelle = requete.Libelle.Trim();
        if (await repository.LibelleExisteAsync(libelle, idExclu: id))
        {
            return LibelleDejaUtilise(libelle);
        }

        typeReparation.Libelle = libelle;
        typeReparation.TarifIndicatif = requete.TarifIndicatif;
        await repository.SauvegarderAsync();

        logger.LogInformation("Type de réparation {Id} modifié", id);
        return ResultatOperation<TypeReparation>.Succes(typeReparation);
    }

    private ResultatOperation<TypeReparation> LibelleDejaUtilise(string libelle)
    {
        logger.LogWarning("Type de réparation refusé : le libellé {Libelle} existe déjà", libelle);
        return ResultatOperation<TypeReparation>.Conflit($"Le type de réparation « {libelle} » existe déjà.");
    }
}
