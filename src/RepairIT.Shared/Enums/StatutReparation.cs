using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

/// <summary>Étapes du cycle de vie d'une réparation (transitions autorisées : voir CycleDeVieReparation).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<StatutReparation>))]
public enum StatutReparation
{
    EnAttente,
    Diagnostic,
    EnCours,
    Termine,
    Livre,
    Annule
}
