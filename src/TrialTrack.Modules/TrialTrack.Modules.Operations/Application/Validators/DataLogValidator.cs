using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.Validators
{
    public static class DataLogValidator
    {
        public static ValidationResultDto ValidateStatusTransition(
            LogStatus current, DataLogStatusTransitionDto dto)
        {
            var errors = new List<ValidationErrorDto>();

            var valid = new Dictionary<LogStatus, List<LogStatus>>
            {
                { LogStatus.Draft,    new List<LogStatus> { LogStatus.Complete } },
                { LogStatus.Complete, new List<LogStatus> { LogStatus.Locked } },
                { LogStatus.Locked,   new List<LogStatus>() }
            };

            if (!valid.TryGetValue(current, out var allowed) || !allowed.Contains(dto.NewStatus))
                errors.Add(new ValidationErrorDto(
                    nameof(dto.NewStatus),
                    $"Invalid transition from '{current}' to '{dto.NewStatus}'. " +
                    $"Allowed: {(allowed?.Count > 0 ? string.Join(", ", allowed) : "none — terminal.")}"));

            return new ValidationResultDto(errors.Count == 0, errors);
        }

        public static ValidationResultDto ValidateEditable(LogStatus current)
        {
            var errors = new List<ValidationErrorDto>();
            if (current == LogStatus.Locked)
                errors.Add(new ValidationErrorDto("Status", "DataLog is Locked and cannot be edited."));
            return new ValidationResultDto(errors.Count == 0, errors);
        }
    }
}
