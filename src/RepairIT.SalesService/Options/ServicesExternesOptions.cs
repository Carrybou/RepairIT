namespace RepairIT.SalesService.Options;

/// <summary>Adresses des microservices interrogés lors d'une vente (section « ServicesExternes »).</summary>
public class ServicesExternesOptions
{
    public const string Section = "ServicesExternes";

    public string Clients { get; set; } = "http://localhost:5106";

    public string Catalogue { get; set; } = "http://localhost:5101";

    public string Utilisateurs { get; set; } = "http://localhost:5102";

    /// <summary>Au-delà de ce délai, un service est considéré comme indisponible.</summary>
    public int DelaiMaximalSecondes { get; set; } = 5;
}
