using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
    public record VisitDto(
     int VisitID,
     int SubjectID,
     int VisitPlanID,
     string VisitPlanName,
     int WindowStartDay,
     int WindowEndDay,
     DateTime ScheduledDate,
     DateTime? ActualDate,
     string Outcome,
     string Notes,
     string Status,
     DateTime CreatedAt,
     DateTime? UpdatedAt
 );

    public record CreateVisitDto(
    int SubjectID,
    int VisitPlanID,
    DateTime ScheduledDate,
    DateTime? ActualDate,
    [Required] VisitOutcome Outcome,  
    [MaxLength(50)] string? Notes,
    [Required] VisitStatus Status
);

    public record UpdateVisitDto(
        DateTime? ActualDate,
        [Required] VisitOutcome Outcome,
        string Notes,
        [Required] VisitStatus Status
    );

    // Status lifecycle transition
    public record VisitStatusTransitionDto(
        [Required] VisitStatus NewStatus,
        [Required] VisitOutcome NewOutcome,
        DateTime? ActualDate,
        string Notes
    );

    // Visit filter
    public record VisitFilterDto(
        int? SubjectID,
        string? Status,
        DateTime? FromDate,
        DateTime? ToDate
    );



}
