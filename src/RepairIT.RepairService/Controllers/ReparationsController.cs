using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.RepairService.Controllers;

/// <summary>Suivi des réparations. La logique métier est déléguée à <see cref="IReparationService"/>.</summary>
[ApiController]
[Route("api/reparations")]
public class ReparationsController(IReparationService reparationService) : ControllerBase
{
    /// <summary>Exemple : /api/reparations?statut=EnCours&amp;clientId=2&amp;inclureArchivees=true</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Reparation>>> Lister([FromQuery] FiltreReparations filtre) =>
        Ok(await reparationService.ListerAsync(filtre));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Reparation>> ObtenirParId(int id)
    {
        var reparation = await reparationService.ObtenirParIdAsync(id);
        return reparation is null ? NotFound() : Ok(reparation);
    }

    [HttpPost]
    public async Task<ActionResult<Reparation>> Enregistrer(EnregistrerReparationRequest requete) =>
        this.EnReponseHttp(await reparationService.EnregistrerAsync(requete),
            reparation => CreatedAtAction(nameof(ObtenirParId), new { id = reparation.Id }, reparation));

    [HttpPut("{id:int}/statut")]
    public async Task<ActionResult<Reparation>> ChangerStatut(int id, ChangerStatutRequest requete) =>
        this.EnReponseHttp(await reparationService.ChangerStatutAsync(id, requete.Statut));

    /// <summary>Le corps est facultatif : sans montant final, le montant estimé au dépôt est conservé.</summary>
    [HttpPost("{id:int}/cloture")]
    public async Task<ActionResult<Reparation>> Cloturer(int id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CloturerReparationRequest? requete) =>
        this.EnReponseHttp(await reparationService.CloturerAsync(id, requete?.MontantFinal));

    [HttpPost("{id:int}/archivage")]
    public async Task<ActionResult<Reparation>> Archiver(int id) =>
        this.EnReponseHttp(await reparationService.ArchiverAsync(id));
}
