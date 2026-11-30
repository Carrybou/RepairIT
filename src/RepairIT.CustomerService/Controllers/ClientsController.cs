using Microsoft.AspNetCore.Mvc;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.CustomerService.Controllers;

/// <summary>Gestion des clients. La logique métier est déléguée à <see cref="IClientService"/>.</summary>
[ApiController]
[Route("api/clients")]
public class ClientsController(IClientService clientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Client>>> Lister() =>
        Ok(await clientService.ListerAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Client>> ObtenirParId(int id)
    {
        var client = await clientService.ObtenirParIdAsync(id);
        return client is null ? NotFound() : Ok(client);
    }

    [HttpPost]
    public async Task<ActionResult<Client>> Ajouter(ClientRequest requete)
    {
        var client = await clientService.AjouterAsync(requete);
        return CreatedAtAction(nameof(ObtenirParId), new { id = client.Id }, client);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Client>> Modifier(int id, ClientRequest requete)
    {
        var client = await clientService.ModifierAsync(id, requete);
        return client is null ? NotFound() : Ok(client);
    }

    [HttpGet("export")]
    public async Task<IActionResult> Exporter() =>
        File(await clientService.ExporterCsvAsync(), "text/csv; charset=utf-8", "clients.csv");
}
