using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
    public record DataLogDto(
        [property: JsonPropertyName("id")] int DataLogID,
        int VisitID,
        string FormName,
        string FieldsJSON,
        string EnteredBy,
        DateTime EnteredDate,
        string Source,
        string Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record CreateDataLogDto(
        [Required] int VisitID,
        [Required][MaxLength(100)] string FormName,
        string FieldsJSON,
        [MaxLength(150)] string EnteredBy,
        [Required] DateTime EnteredDate,
        [Required] LogSource Source,
        [Required] LogStatus Status
    );

    public record UpdateDataLogDto(
        string FieldsJSON,
        [MaxLength(150)] string EnteredBy,
        [Required] DateTime EnteredDate,
        [Required] LogSource Source,
        [Required] LogStatus Status
    );

    //DataLog status transition
    public record DataLogStatusTransitionDto(
        [Required] LogStatus NewStatus,
        string Notes
    );

    // DataLog filter
    public record DataLogFilterDto(
        int? VisitID,
        DateTime? FromDate,
        DateTime? ToDate,
        string? Status
    );

    // Validation responses
    public record ValidationErrorDto(string Field, string Message);
    public record ValidationResultDto(bool IsValid, IEnumerable<ValidationErrorDto> Errors);
}