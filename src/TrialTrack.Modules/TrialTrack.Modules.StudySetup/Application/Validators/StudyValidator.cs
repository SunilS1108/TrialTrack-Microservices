using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Validators
{
    public static class StudyValidator
    {
        

        public static ValidationResultDto ValidateDates(DateTime startDate, DateTime endDate)
        {
            var errors = new List<ValidationErrorDto>();

            if (endDate <= startDate)
                errors.Add(new ValidationErrorDto(
                    nameof(endDate),
                    "EndDate must be after StartDate."));

            if (startDate < DateTime.UtcNow.Date.AddYears(-1))
                errors.Add(new ValidationErrorDto(
                    nameof(startDate),
                    "StartDate cannot be more than 1 year in the past."));

            return new ValidationResultDto(errors.Count == 0, errors);
        }

        public static ValidationResultDto ValidateAllocationRatios(
            IEnumerable<StudyArm> existingArms,
            string newRatio,
            int? excludeArmId = null)
        {
            var errors = new List<ValidationErrorDto>();

            if (!double.TryParse(newRatio, out double newRatioValue))
            {
                errors.Add(new ValidationErrorDto(
                    "AllocationRatio",
                    $"AllocationRatio '{newRatio}' is not a valid number."));
                return new ValidationResultDto(false, errors);
            }

            var otherArms = existingArms
                .Where(a => excludeArmId == null || a.Id != excludeArmId.Value)
                .ToList();

            double totalExisting = 0;
            foreach (var arm in otherArms)
            {
                if (double.TryParse(arm.AllocationRatio, out double r))
                    totalExisting += r;
            }

            double total = totalExisting + newRatioValue;

            if (total > 100)
                errors.Add(new ValidationErrorDto(
                    "AllocationRatio",
                    $"Total allocation ratio would exceed 100%. " +
                    $"Current total: {totalExisting}%, " +
                    $"New value: {newRatioValue}%, " +
                    $"Combined: {total}%."));

            return new ValidationResultDto(errors.Count == 0, errors);
        }


        public static ValidationResultDto ValidateCreateStudy(CreateStudyDto dto)
        {
            var errors = new List<ValidationErrorDto>();

            if (string.IsNullOrWhiteSpace(dto.ProtocolNo))
                errors.Add(new ValidationErrorDto(
                    nameof(dto.ProtocolNo), "ProtocolNo is required."));

            if (string.IsNullOrWhiteSpace(dto.Title))
                errors.Add(new ValidationErrorDto(
                    nameof(dto.Title), "Title is required."));

            var dateValidation = ValidateDates(dto.StartDate, dto.EndDate);
            if (!dateValidation.IsValid)
                errors.AddRange(dateValidation.Errors);

            return new ValidationResultDto(errors.Count == 0, errors);
        }
    }
}

