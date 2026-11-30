using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Controllers;

/// <summary>Types de réparation proposés par l'atelier. La logique métier est déléguée à <see cref="ITypeReparationService"/>.</summary>
[ApiController]
[Route("api/types-reparation")]
public class TypesReparationController(ITypeReparationService typeReparationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TypeReparation>>> Lister() =>
        Ok(await typeReparationService.ListerAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TypeReparation>> ObtenirParId(int id)
    {
        var typeReparation = await typeReparationService.ObtenirParIdAsync(id);
        return typeReparation is null ? NotFound() : Ok(typeReparation);
    }

    [HttpPost]
    public async Task<ActionResult<TypeReparation>> Ajouter(TypeReparationRequest requete) =>
        this.EnReponseHttp(await typeReparationService.AjouterAsync(requete),
            typeReparation => CreatedAtAction(nameof(ObtenirParId), new { id = typeReparation.Id }, typeReparation));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TypeReparation>> Modifier(int id, TypeReparationRequest requete) =>
        this.EnReponseHttp(await typeReparationService.ModifierAsync(id, requete));
}
