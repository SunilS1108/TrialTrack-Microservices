using System;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
    public class SAEReportDTO
    {
        public record SAEReportCreateRequest(
            int AEID,
            DateTime ReportedDate,
            int ReporterUserID,
            string RegulatoryRef,
            string ActionsTaken,
            TrialTrack.SharedKernel.Enums.Enum.SAEStatus Status
        );

        public record SAEReportUpdateRequest(
            int AEID,
            DateTime ReportedDate,
            int ReporterUserID,
            string RegulatoryRef,
            string ActionsTaken,
            TrialTrack.SharedKernel.Enums.Enum.SAEStatus Status
        );

        public record SAEReportResponse(
            int Id,
            int AEID,
            DateTime ReportedDate,
            int ReporterUserID,
            string RegulatoryRef,
            string ActionsTaken,
            TrialTrack.SharedKernel.Enums.Enum.SAEStatus Status,
            DateTime CreatedAt,
            DateTime? UpdatedAt
        );

        public static SAEReportResponse FromEntity(SAEReport e)
            => new(
                e.Id,
                e.AEID,
                e.ReportedDate,
                e.ReporterUserID,
                e.RegulatoryRef,
                e.ActionsTaken,
                e.Status,
                e.CreatedAt,
                e.UpdatedAt
            );
    }
}
