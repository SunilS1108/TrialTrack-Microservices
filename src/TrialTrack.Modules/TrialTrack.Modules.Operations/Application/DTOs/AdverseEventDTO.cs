using System;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
    public class AdverseEventDTO
    {
        public record AdverseEventCreateRequest(
            int SubjectID,
            DateTime OnsetDate,
            string EventTerm,
            TrialTrack.SharedKernel.Enums.Enum.AESeverity Severity,
            TrialTrack.SharedKernel.Enums.Enum.EventYesNo Serious,
            TrialTrack.SharedKernel.Enums.Enum.AECausality Causality,
            TrialTrack.SharedKernel.Enums.Enum.AEOutcome Outcome,
            string Narrative,
            TrialTrack.SharedKernel.Enums.Enum.AEStatus Status
        );

        public record AdverseEventUpdateRequest(
            int SubjectID,
            DateTime OnsetDate,
            string EventTerm,
            TrialTrack.SharedKernel.Enums.Enum.AESeverity Severity,
            TrialTrack.SharedKernel.Enums.Enum.EventYesNo Serious,
            TrialTrack.SharedKernel.Enums.Enum.AECausality Causality,
            TrialTrack.SharedKernel.Enums.Enum.AEOutcome Outcome,
            string Narrative,
            TrialTrack.SharedKernel.Enums.Enum.AEStatus Status
        );

        public record AdverseEventResponse(
            int Id,
            int SubjectID,
            DateTime OnsetDate,
            string EventTerm,
            TrialTrack.SharedKernel.Enums.Enum.AESeverity Severity,
            TrialTrack.SharedKernel.Enums.Enum.EventYesNo Serious,
            TrialTrack.SharedKernel.Enums.Enum.AECausality Causality,
            TrialTrack.SharedKernel.Enums.Enum.AEOutcome Outcome,
            string Narrative,
            TrialTrack.SharedKernel.Enums.Enum.AEStatus Status,
            DateTime CreatedAt,
            DateTime? UpdatedAt
        );

        public static AdverseEventResponse FromEntity(AdverseEvent e)
            => new(
                e.Id,
                e.SubjectID,
                e.OnsetDate,
                e.EventTerm,
                e.Severity,
                e.Serious,
                e.Causality,
                e.Outcome,
                e.Narrative,
                e.Status,
                e.CreatedAt,
                e.UpdatedAt
            );
    }
}
