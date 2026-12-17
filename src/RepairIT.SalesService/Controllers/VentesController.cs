using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.SalesService.Controllers;

/// <summary>Enregistrement et historique des ventes. La logique métier est déléguée à <see cref="IVenteService"/>.</summary>
[ApiController]
[Route("api/ventes")]
public class VentesController(IVenteService venteService) : ControllerBase
{
    /// <summary>Historique. Exemple : /api/ventes?du=2026-11-01&amp;au=2026-11-30&amp;clientId=2</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Vente>>> Lister([FromQuery] FiltreVentes filtre) =>
        Ok(await venteService.ListerAsync(filtre));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Vente>> ObtenirParId(int id)
    {
        var vente = await venteService.ObtenirParIdAsync(id);
        return vente is null ? NotFound() : Ok(vente);
    }

    /// <summary>201 si la vente est enregistrée, 422 si une référence est invalide, 409 si le stock est insuffisant.</summary>
    [HttpPost]
    public async Task<ActionResult<Vente>> Enregistrer(EnregistrerVenteRequest requete) =>
        this.EnReponseHttp(await venteService.EnregistrerAsync(requete),
            vente => CreatedAtAction(nameof(ObtenirParId), new { id = vente.Id }, vente));
}
