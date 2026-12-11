using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;
using RepairIT.Shared.Statistiques;

namespace RepairIT.SalesService.Repositories;

public class VenteRepository(SalesDbContext context) : IVenteRepository
{
    public Task<List<Vente>> ListerAsync(FiltreVentes filtre, int? nombreMaximum = null)
    {
        var requete = Filtrer(filtre).OrderByDescending(v => v.DateVente).ThenByDescending(v => v.Id);
        return (nombreMaximum is { } nombre ? requete.Take(nombre) : requete).ToListAsync();
    }

    public Task<Vente?> TrouverParIdAsync(int id) =>
        context.Ventes.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

    public async Task AjouterAsync(Vente vente)
    {
        context.Ventes.Add(vente);
        await context.SaveChangesAsync();
    }

    public async Task<List<ChiffreAffairesMensuel>> CalculerChiffreAffairesParMoisAsync(FiltreVentes filtre)
    {
        // Projection anonyme puis tri en base ; la conversion en record se fait ensuite en mémoire.
        var mois = await Filtrer(filtre)
            .GroupBy(v => new { v.DateVente.Year, v.DateVente.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, NombreVentes = g.Count(), Montant = g.Sum(v => v.Montant) })
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .ToListAsync();

        return mois.Select(m => new ChiffreAffairesMensuel(m.Year, m.Month, m.NombreVentes, m.Montant)).ToList();
    }

    public async Task<List<ProduitVendu>> ListerTopProduitsAsync(FiltreVentes filtre, int nombre)
    {
        var produits = await Filtrer(filtre)
            .GroupBy(v => new { v.OrdinateurId, v.NomOrdinateur })
            .Select(g => new
            {
                g.Key.OrdinateurId,
                g.Key.NomOrdinateur,
                Quantite = g.Sum(v => v.Quantite),
                Montant = g.Sum(v => v.Montant)
            })
            .OrderByDescending(p => p.Quantite).ThenByDescending(p => p.Montant).ThenBy(p => p.OrdinateurId)
            .Take(nombre)
            .ToListAsync();

        return produits.Select(p => new ProduitVendu(p.OrdinateurId, p.NomOrdinateur, p.Quantite, p.Montant)).ToList();
    }

    public async Task<StatistiquesVentes> CalculerStatistiquesAsync(FiltreVentes filtre)
    {
        var ventes = Filtrer(filtre);

        // Les requêtes sont exécutées l'une après l'autre : un DbContext n'accepte pas d'opérations simultanées.
        var nombreVentes = await ventes.CountAsync();
        var quantiteVendue = await ventes.SumAsync(v => v.Quantite);
        var chiffreAffaires = await ventes.SumAsync(v => v.Montant);
        var nombreClients = await ventes.Select(v => v.ClientId).Distinct().CountAsync();
        var parVendeur = await ventes
            .GroupBy(v => v.UtilisateurId)
            .Select(g => new { UtilisateurId = g.Key, NombreVentes = g.Count(), Montant = g.Sum(v => v.Montant) })
            .OrderByDescending(v => v.Montant).ThenBy(v => v.UtilisateurId)
            .ToListAsync();

        var panierMoyen = nombreVentes == 0 ? 0m : Math.Round(chiffreAffaires / nombreVentes, 2);

        return new StatistiquesVentes(nombreVentes, quantiteVendue, chiffreAffaires, panierMoyen, nombreClients,
            parVendeur.Select(v => new VentesParVendeur(v.UtilisateurId, v.NombreVentes, v.Montant)).ToList());
    }

    /// <summary>Compose la clause WHERE à partir des seuls critères renseignés.</summary>
    private IQueryable<Vente> Filtrer(FiltreVentes filtre)
    {
        IQueryable<Vente> requete = context.Ventes.AsNoTracking();

        if (filtre.Du is { } du)
        {
            var debut = EnUtc(du.Date);
            requete = requete.Where(v => v.DateVente >= debut);
        }

        if (filtre.Au is { } au)
        {
            // Borne incluse : on garde tout ce qui précède le lendemain à minuit.
            var fin = EnUtc(au.Date.AddDays(1));
            requete = requete.Where(v => v.DateVente < fin);
        }

        if (filtre.ClientId is { } clientId)
        {
            requete = requete.Where(v => v.ClientId == clientId);
        }

        if (filtre.UtilisateurId is { } utilisateurId)
        {
            requete = requete.Where(v => v.UtilisateurId == utilisateurId);
        }

        if (filtre.OrdinateurId is { } ordinateurId)
        {
            requete = requete.Where(v => v.OrdinateurId == ordinateurId);
        }

        return requete;
    }

    /// <summary>Npgsql refuse de comparer une colonne « timestamp with time zone » à une date sans fuseau : on la déclare UTC.</summary>
    private static DateTime EnUtc(DateTime date) => DateTime.SpecifyKind(date, DateTimeKind.Utc);
}
