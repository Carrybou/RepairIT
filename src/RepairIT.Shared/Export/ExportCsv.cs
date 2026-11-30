using System.Globalization;
using System.Text;

namespace RepairIT.Shared.Export;

/// <summary>Colonne d'un export CSV : son en-tête et la façon de lire sa valeur sur une ligne.</summary>
public record ColonneCsv<T>(string Entete, Func<T, object?> Valeur);

/// <summary>
/// Génère des fichiers CSV qu'Excel en français ouvre directement : séparateur « ; », nombres et dates au format
/// français, UTF-8 avec BOM pour les accents.
/// </summary>
public static class ExportCsv
{
    private const char Separateur = ';';
    private const string FinDeLigne = "\r\n";
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("fr-FR");
    private static readonly char[] CaracteresAProteger = [Separateur, '"', '\n', '\r'];

    public static byte[] Generer<T>(IEnumerable<T> lignes, IReadOnlyList<ColonneCsv<T>> colonnes)
    {
        var csv = new StringBuilder();
        AjouterLigne(csv, colonnes.Select(colonne => colonne.Entete));

        foreach (var ligne in lignes)
        {
            AjouterLigne(csv, colonnes.Select(colonne => NeutraliserFormule(Formater(colonne.Valeur(ligne)))));
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
    }

    private static void AjouterLigne(StringBuilder csv, IEnumerable<string> cellules) =>
        csv.Append(string.Join(Separateur, cellules.Select(Echapper))).Append(FinDeLigne);

    private static string Formater(object? valeur) => Convert.ToString(valeur, Culture) ?? string.Empty;

    /// <summary>Entoure de guillemets une cellule contenant le séparateur, un guillemet ou un saut de ligne (RFC 4180).</summary>
    private static string Echapper(string cellule) =>
        cellule.IndexOfAny(CaracteresAProteger) < 0 ? cellule : $"\"{cellule.Replace("\"", "\"\"")}\"";

    /// <summary>
    /// Empêche l'injection de formules : Excel exécuterait une cellule « =HYPERLINK(…) » saisie dans un nom de client.
    /// Un numéro de téléphone comme « +33 6 12 34 56 78 » reste intact.
    /// </summary>
    private static string NeutraliserFormule(string cellule) => EstFormule(cellule) ? "'" + cellule : cellule;

    private static bool EstFormule(string cellule) => cellule.Length > 0 && cellule[0] switch
    {
        '=' or '@' or '\t' or '\r' => true,
        '+' or '-' => !cellule.All(caractere => char.IsDigit(caractere) || " .,+-()".Contains(caractere)),
        _ => false
    };
}
