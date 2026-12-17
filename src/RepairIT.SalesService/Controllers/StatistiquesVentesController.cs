using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Requests;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Controllers;

/// <summary>Chiffre d'affaires, produits les plus vendus et statistiques, filtrables par période (?du=…&amp;au=…).</summary>
[ApiController]
[Route("api/ventes")]
public class StatistiquesVentesController(IStatistiquesVentesService statistiquesService) : ControllerBase
{
    private const string TypeCsv = "text/csv; charset=utf-8";

    [HttpGet("chiffre-affaires")]
    public async Task<ActionResult<ChiffreAffaires>> ChiffreAffaires([FromQuery] FiltreVentes filtre) =>
        Ok(await statistiquesService.CalculerChiffreAffairesAsync(filtre));

    [HttpGet("chiffre-affaires/export")]
    public async Task<IActionResult> ExporterChiffreAffaires([FromQuery] FiltreVentes filtre) =>
        File(await statistiquesService.ExporterChiffreAffairesAsync(filtre), TypeCsv, "chiffre-affaires.csv");

    /// <summary>Exemple : /api/ventes/top-produits?nombre=3&amp;du=2026-01-01</summary>
    [HttpGet("top-produits")]
    public async Task<ActionResult<IReadOnlyList<ProduitVendu>>> TopProduits([FromQuery] FiltreVentes filtre,
        [FromQuery, Range(1, 50)] int nombre = 5) =>
        Ok(await statistiquesService.ListerTopProduitsAsync(filtre, nombre));

    [HttpGet("top-produits/export")]
    public async Task<IActionResult> ExporterTopProduits([FromQuery] FiltreVentes filtre,
        [FromQuery, Range(1, 50)] int nombre = 5) =>
        File(await statistiquesService.ExporterTopProduitsAsync(filtre, nombre), TypeCsv, "top-produits.csv");

    [HttpGet("statistiques")]
    public async Task<ActionResult<StatistiquesVentes>> Statistiques([FromQuery] FiltreVentes filtre) =>
        Ok(await statistiquesService.CalculerStatistiquesAsync(filtre));
}
