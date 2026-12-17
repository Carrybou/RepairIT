using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Controllers;

/// <summary>Tableau de bord commercial : toutes les données de la page d'accueil du gestionnaire en un seul appel.</summary>
[ApiController]
[Route("api/tableau-de-bord")]
public class TableauDeBordController(IStatistiquesVentesService statistiquesService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<TableauDeBord>> Obtenir() => Ok(await statistiquesService.ObtenirTableauDeBordAsync());
}
