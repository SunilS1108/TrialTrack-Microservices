using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
    public record EligibilityRuleDto(
        [property: JsonPropertyName("id")] int RuleID,
        int StudyID,
        string RuleType,
        string ExpressionJSON,
        string Severity,
        string Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record CreateEligibilityRuleDto(
        [Required] int StudyID,
        [Required] RuleType RuleType,
        [Required] string ExpressionJSON,
        [Required] RuleSeverity Severity,
        [Required][MaxLength(50)] string Status
    );

    public record UpdateEligibilityRuleDto(
        [Required] RuleType RuleType,
        [Required] string ExpressionJSON,
        [Required] RuleSeverity Severity,
        [Required][MaxLength(50)] string Status
    );

    // Validation Error DTOs

    public record ValidationErrorDto(
        string Field,
        string Message
    );

    public record ValidationResultDto(
        bool IsValid,
        IEnumerable<ValidationErrorDto> Errors
    );
}