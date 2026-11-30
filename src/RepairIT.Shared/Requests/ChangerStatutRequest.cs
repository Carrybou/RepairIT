using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Requests;

public record ChangerStatutRequest([EnumDataType(typeof(StatutReparation))] StatutReparation Statut);
