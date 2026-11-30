using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;

namespace RepairIT.RepairService.Controllers;

public static class ResultatOperationExtensions
{
    /// <summary>Traduit l'issue d'une opération métier en code HTTP : 200 (ou <paramref name="succes"/>), 404, 422 ou 409.</summary>
    public static ActionResult EnReponseHttp<T>(this ControllerBase controller, ResultatOperation<T> resultat,
        Func<T, ActionResult>? succes = null) => resultat.Issue switch
    {
        IssueOperation.Succes => succes?.Invoke(resultat.Valeur!) ?? controller.Ok(resultat.Valeur),
        IssueOperation.Introuvable => controller.NotFound(),
        IssueOperation.Invalide => controller.UnprocessableEntity(resultat.Erreur),
        _ => controller.Conflict(resultat.Erreur)
    };
}
