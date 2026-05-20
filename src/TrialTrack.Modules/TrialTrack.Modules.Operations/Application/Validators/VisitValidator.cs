using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.Validators
{
    public static class VisitValidator
    {
        

        public static ValidationResultDto ValidateVisitWindow(
            CreateVisitDto dto,
            VisitPlan visitPlan,
            DateTime studyStartDate)
        {
            var errors = new List<ValidationErrorDto>();

            var today = DateTime.UtcNow.Date;

            if (dto.ScheduledDate.Date < today)
                errors.Add(new ValidationErrorDto(
                    nameof(dto.ScheduledDate),
                    $"ScheduledDate must be today ({today:yyyy-MM-dd}) " +
                    $"or later. You entered {dto.ScheduledDate:yyyy-MM-dd}."));

            // ActualDate can be in the past (you record when a visit actually
            // happened), but it can't be in the future.
            if (dto.ActualDate.HasValue && dto.ActualDate.Value.Date > today)
                errors.Add(new ValidationErrorDto(
                    nameof(dto.ActualDate),
                    $"ActualDate cannot be in the future. " +
                    $"You entered {dto.ActualDate.Value:yyyy-MM-dd}."));

            return new ValidationResultDto(errors.Count == 0, errors);
        }

        public static ValidationResultDto ValidateStatusTransition(
            VisitStatus current, VisitStatusTransitionDto dto)
        {
            var errors = new List<ValidationErrorDto>();

            var valid = new Dictionary<VisitStatus, List<VisitStatus>>
            {
                { VisitStatus.Open,   new List<VisitStatus> { VisitStatus.Locked } },
                { VisitStatus.Locked, new List<VisitStatus>() }
            };

            if (!valid.TryGetValue(current, out var allowed) || !allowed.Contains(dto.NewStatus))
                errors.Add(new ValidationErrorDto(
                    nameof(dto.NewStatus),
                    $"Invalid transition from '{current}' to '{dto.NewStatus}'. " +
                    $"Allowed: {(allowed?.Count > 0 ? string.Join(", ", allowed) : "none — terminal.")}"));

            if (dto.NewOutcome == VisitOutcome.Completed && !dto.ActualDate.HasValue)
                errors.Add(new ValidationErrorDto(
                    nameof(dto.ActualDate),
                    "ActualDate is required when marking visit as Completed."));

            return new ValidationResultDto(errors.Count == 0, errors);
        }

    }
}