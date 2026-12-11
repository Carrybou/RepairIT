using RepairIT.Shared.Models;
using RepairIT.Shared.Requests;

namespace RepairIT.SalesService.Services;

/// <summary>Règles métier des ventes : enregistrement et historique.</summary>
public interface IVenteService
{
    /// <summary>Historique des ventes, les plus récentes en premier.</summary>
    Task<IReadOnlyList<Vente>> ListerAsync(FiltreVentes filtre);

    Task<Vente?> ObtenirParIdAsync(int id);

    /// <summary>
    /// Enregistre la vente au prix du catalogue après avoir vérifié le client, le vendeur et le stock disponible,
    /// puis retire la quantité vendue du stock.
    /// </summary>
    Task<ResultatOperation<Vente>> EnregistrerAsync(EnregistrerVenteRequest requete);
}
