using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
    public record VisitPlanDto(
        [property: JsonPropertyName("id")] int VisitPlanID,
        int StudyID,
        string Name,
        int WindowStartDay,
        int WindowEndDay,
        string RequiredFlag,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record CreateVisitPlanDto(
        [Required] int StudyID,
        [Required][MaxLength(100)] string Name,
        [Required] int WindowStartDay,
        [Required] int WindowEndDay,
        [Required] YesNo RequiredFlag
    );

    public record UpdateVisitPlanDto(
        [Required][MaxLength(100)] string Name,
        [Required] int WindowStartDay,
        [Required] int WindowEndDay,
        [Required] YesNo RequiredFlag
    );
}