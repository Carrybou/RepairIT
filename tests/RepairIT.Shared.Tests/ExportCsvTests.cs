using System.Text;
using RepairIT.Shared.Export;

namespace RepairIT.Shared.Tests;

public class ExportCsvTests
{
    private record Ligne(string Nom, decimal Montant);

    private static readonly ColonneCsv<Ligne>[] Colonnes =
    [
        new("Nom", l => l.Nom),
        new("Montant", l => l.Montant)
    ];

    private static string GenererTexte(params Ligne[] lignes) =>
        Encoding.UTF8.GetString(ExportCsv.Generer(lignes, Colonnes)).TrimStart('﻿');

    [Fact]
    public void Generer_CommenceParLeBomUtf8PourQuExcelAfficheLesAccents()
    {
        var octets = ExportCsv.Generer([new Ligne("Élodie", 1m)], Colonnes);

        Assert.Equal(Encoding.UTF8.GetPreamble(), octets.Take(3));
    }

    [Fact]
    public void Generer_EcritLEnTeteEtUneLigneParElementAuFormatFrancais()
    {
        var csv = GenererTexte(new Ligne("Dupont", 12.5m), new Ligne("Martin", 1000m));

        Assert.Equal("Nom;Montant\r\nDupont;12,5\r\nMartin;1000\r\n", csv);
    }

    [Theory]
    [InlineData("Rue A; Paris", "\"Rue A; Paris\"")]
    [InlineData("Le \"Geek\"", "\"Le \"\"Geek\"\"\"")]
    [InlineData("Ligne 1\nLigne 2", "\"Ligne 1\nLigne 2\"")]
    public void Generer_EntoureDeGuillemetsLesCellulesSpeciales(string valeur, string celluleAttendue)
    {
        var csv = GenererTexte(new Ligne(valeur, 0m));

        Assert.Contains($"\r\n{celluleAttendue};0\r\n", csv);
    }

    [Theory]
    [InlineData("=HYPERLINK(\"http://pirate\")")]
    [InlineData("@SUM(A1)")]
    [InlineData("+cmd|' /C calc'!A0")]
    [InlineData("-2+3+cmd|' /C calc'!A0")]
    public void Generer_NeutraliseLesFormules(string valeur)
    {
        var celluleNom = GenererTexte(new Ligne(valeur, 0m)).Split("\r\n")[1].TrimStart('"');

        Assert.StartsWith("'", celluleNom);
    }

    [Fact]
    public void Generer_ConserveLesNumerosDeTelephoneInternationaux()
    {
        var csv = GenererTexte(new Ligne("+33 6 12 34 56 78", 0m));

        Assert.Contains("\r\n+33 6 12 34 56 78;", csv);
    }

    [Fact]
    public void Generer_ValeurNulle_DonneUneCelluleVide()
    {
        var csv = Encoding.UTF8.GetString(ExportCsv.Generer([1], [new ColonneCsv<int>("Email", _ => null)]));

        Assert.EndsWith("Email\r\n\r\n", csv);
    }
}
