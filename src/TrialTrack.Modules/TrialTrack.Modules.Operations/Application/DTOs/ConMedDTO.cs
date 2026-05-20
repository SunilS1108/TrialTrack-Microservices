using System;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
    public class ConMedDTO
    {
        public record ConMedCreateRequest(
            int SubjectID,
            string DrugName,
            decimal Dose,
            string Unit,
            string Frequency,
            string Route,
            DateTime StartDate,
            DateTime? EndDate,
            string Indication
        );

        public record ConMedUpdateRequest(
            int SubjectID,
            string DrugName,
            decimal Dose,
            string Unit,
            string Frequency,
            string Route,
            DateTime StartDate,
            DateTime? EndDate,
            string Indication,
            TrialTrack.SharedKernel.Enums.Enum.ConMedStatus Status
        );

        public record ConMedResponse(
            int Id,
            int SubjectID,
            string DrugName,
            double Dose,
            string Unit,
            string Frequency,
            string Route,
            string Indication,
            DateTime StartDate,
            DateTime? EndDate,
            TrialTrack.SharedKernel.Enums.Enum.ConMedStatus Status,
            DateTime CreatedAt,
            DateTime? UpdatedAt
        );

        public static ConMedResponse FromEntity(ConMed e)
            => new(
                e.Id,
                e.SubjectID,
                e.DrugName,
                e.Dose,
                e.Unit,
                e.Frequency,
                e.Route,
                e.Indication,
                e.StartDate,
                e.EndDate,
                e.Status,
                e.CreatedAt,
                e.UpdatedAt
            );
    }
}
