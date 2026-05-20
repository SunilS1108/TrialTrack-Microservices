using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
    public record StudyDto(
        [property: JsonPropertyName("id")] int StudyID,
        string ProtocolNo,
        string Title,
        string Phase,
        string Indication,
        DateTime StartDate,
        DateTime EndDate,
        string Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record StudyDetailDto(
        [property: JsonPropertyName("id")] int StudyID,
        string ProtocolNo,
        string Title,
        string Phase,
        string Indication,
        DateTime StartDate,
        DateTime EndDate,
        string Status,
        IEnumerable<StudyArmDto> Arms,
        IEnumerable<SiteDto> Sites,
        IEnumerable<EligibilityRuleDto> EligibilityRules,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record CreateStudyDto(
        [Required][MaxLength(50)] string ProtocolNo,
        [Required][MaxLength(255)] string Title,
        [Required] StudyPhase Phase,
        [MaxLength(150)] string Indication,
        [Required] DateTime StartDate,
        [Required] DateTime EndDate,
        [Required][MaxLength(50)] string Status
    );

    public record UpdateStudyDto(
        [Required][MaxLength(255)] string Title,
        [Required] StudyPhase Phase,
        [MaxLength(150)] string Indication,
        [Required] DateTime StartDate,
        [Required] DateTime EndDate,
        [Required][MaxLength(50)] string Status
    );
}