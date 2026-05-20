using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
    public record StudyArmDto(
        [property: JsonPropertyName("id")] int ArmID,
        int StudyID,
        string ArmName,
        string AllocationRatio,
        string Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record CreateStudyArmDto(
        [Required] int StudyID,
        [Required][MaxLength(100)] string ArmName,
        [Required][MaxLength(50)] string AllocationRatio,
        [Required][MaxLength(50)] string Status
    );

    public record UpdateStudyArmDto(
        [Required][MaxLength(100)] string ArmName,
        [Required][MaxLength(50)] string AllocationRatio,
        [Required][MaxLength(50)] string Status
    );
}