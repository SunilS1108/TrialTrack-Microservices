using System;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
    public class LabResultDTO
    {
        public record LabResultCreateRequest(
            int SubjectID,
            int VisitID,
            string Analyte,
            double Value,
            string Unit,
            string RefRangeJSON,
            TrialTrack.SharedKernel.Enums.Enum.LabFlag Flag,
            DateTime CollectedDate,
            DateTime? ReportedDate,
            string SourceURI
        );

        public record LabResultUpdateRequest(
            int SubjectID,
            int VisitID,
            string Analyte,
            double Value,
            string Unit,
            string RefRangeJSON,
            TrialTrack.SharedKernel.Enums.Enum.LabFlag Flag,
            DateTime CollectedDate,
            DateTime? ReportedDate,
            string SourceURI
        );

        public record LabResultResponse(
            int Id,
            int SubjectID,
            int VisitID,
            string Analyte,
            double Value,
            string Unit,
            string RefRangeJSON,
            TrialTrack.SharedKernel.Enums.Enum.LabFlag Flag,
            DateTime CollectedDate,
            DateTime? ReportedDate,
            string SourceURI,
            DateTime CreatedAt,
            DateTime? UpdatedAt
        );

        public static LabResultResponse FromEntity(LabResult e)
            => new(
                e.Id,
                e.SubjectID,
                e.VisitID,
                e.Analyte,
                e.Value,
                e.Unit,
                e.RefRangeJSON,
                e.Flag,
                e.CollectedDate,
                e.ReportedDate,
                e.SourceURI,
                e.CreatedAt,
                e.UpdatedAt
            );
    }
}
