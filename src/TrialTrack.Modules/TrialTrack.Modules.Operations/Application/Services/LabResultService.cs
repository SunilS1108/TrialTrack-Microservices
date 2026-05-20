using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;

namespace TrialTrack.Modules.Operations.Application.Services
{
    public class LabResultService : ILabResultService
    {
        private readonly ILabResultRepository _repo;
        private readonly EnrollmentHttpClient _enrollmentHttpClient;
        private readonly VisitHttpClient _visitHttpClient;

        public LabResultService(ILabResultRepository repo, EnrollmentHttpClient enrollmentHttpClient, VisitHttpClient visitHttpClient)
        {
            _repo = repo;
            _enrollmentHttpClient = enrollmentHttpClient;
            _visitHttpClient = visitHttpClient;
        }

        public async Task<LabResult> CreateAsync(LabResultDTO.LabResultCreateRequest request)
        {
            var entity = new LabResult
            {
                SubjectID = request.SubjectID,
                VisitID = request.VisitID,
                Analyte = request.Analyte,
                Value = (double)request.Value,
                Unit = request.Unit,
                RefRangeJSON = request.RefRangeJSON,
                Flag = request.Flag,
                CollectedDate = request.CollectedDate,
                ReportedDate = request.ReportedDate,
                SourceURI = request.SourceURI
            };

            return await _repo.AddAsync(entity);
        }

        public Task DeleteAsync(int id)
        {
            return _repo.DeleteAsync(id);
        }

        public Task<IEnumerable<LabResult>> GetAllAsync()
        {
            return _repo.GetAllAsync();
        }

        public Task<LabResult?> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }

        public Task<IEnumerable<LabResult>> GetBySubjectAsync(int subjectId)
        {
            return _repo.GetBySubjectAsync(subjectId);
        }

        public async Task UpdateAsync(int id, LabResultDTO.LabResultUpdateRequest request)
        {
            var ent = await _repo.GetByIdAsync(id);
            if (ent == null) return;

            ent.SubjectID = request.SubjectID;
            ent.VisitID = request.VisitID;
            ent.Analyte = request.Analyte;
            ent.Value = (double)request.Value;
            ent.Unit = request.Unit;
            ent.RefRangeJSON = request.RefRangeJSON;
            ent.Flag = request.Flag;
            ent.CollectedDate = request.CollectedDate;
            ent.ReportedDate = request.ReportedDate;
            ent.SourceURI = request.SourceURI;

            ent.UpdatedAt = System.DateTime.UtcNow;
            await _repo.UpdateAsync(ent);
        }

        public async Task<IEnumerable<LabResultSubjectDto>> GetAllWithSubjectAsync()
        {
            
            var labResults = await _repo.GetAllAsync();

            var subjectIds = labResults.Select(lr => lr.SubjectID).Distinct();
            var subjects = await _enrollmentHttpClient.GetSubjectsForIdsAsync(subjectIds);

            return labResults.Select(lr =>
            {
                subjects.TryGetValue(lr.SubjectID, out var subject);
                return new LabResultSubjectDto
                {
                    LabResultID = lr.Id,
                    SubjectID = lr.SubjectID,
                    SubjectCode = subject?.SubjectCode ?? "Unknown",
                    SubjectStatus = subject?.Status ?? "Unknown",
                    VisitID = lr.VisitID,
                    Analyte = lr.Analyte,
                    Value = lr.Value,
                    Unit = lr.Unit,
                    RefRangeJSON = lr.RefRangeJSON,
                    Flag = lr.Flag.ToString(),
                    CollectedDate = lr.CollectedDate,
                    ReportedDate = lr.ReportedDate,
                    SourceURI = lr.SourceURI,
                    CreatedAt = lr.CreatedAt,
                    UpdatedAt = lr.UpdatedAt
                };
            });
        }

		public async Task<LabResultVisitDto?> GetByIdWithVisitAsync(int id)
		{
			var lab = await _repo.GetByIdAsync(id);
			if (lab == null) return null;

			var visit = await _visitHttpClient
				.GetVisitByIdAsync(lab.VisitID);
		
			return new LabResultVisitDto
			{
				LabResID = lab.Id,
				SubjectID = lab.SubjectID,
				VisitID = lab.VisitID,
				Value = lab.Value,
				Unit = lab.Unit,
				RefRangeJSON = lab.RefRangeJSON ?? string.Empty,
				Flag = lab.Flag.ToString(),
				CollectedDate = lab.CollectedDate,
				ReportedDate = lab.ReportedDate,
				SourceURI = lab.SourceURI ?? string.Empty,

				VisitScheduledDate = visit?.ScheduledDate,
				VisitActualDate = visit?.ActualDate,
				VisitOutcome = visit?.Outcome ?? "Unknown",
				VisitStatus = visit?.Status ?? "Unknown",
				VisitPlanID = visit?.VisitPlanID ?? 0
			};
		}

		public async Task<IEnumerable<LabResultByStudySiteDto>>GetByStudyAndSiteAsync(int studyId, int siteId)
		{
			var subjects = await _enrollmentHttpClient.GetSubjectsByStudyAndSiteAsync(studyId, siteId);

			
			if (subjects.Count == 0)
				return Enumerable
					.Empty<LabResultByStudySiteDto>();

			
			var subjectIds = subjects.Keys.ToList();

			
			var labResults = await _repo
				.GetBySubjectIdsAsync(subjectIds);

			var labList = labResults.ToList();

			if (labList.Count == 0)
				return Enumerable
					.Empty<LabResultByStudySiteDto>();

			return labList.Select(l =>
			{
				subjects.TryGetValue(
					l.SubjectID, out var subject);

				return new LabResultByStudySiteDto
				{
					LabResID = l.Id,
					SubjectID = l.SubjectID,
					VisitID = l.VisitID,
					Analyte = l.Analyte,
					Value = l.Value,
					Units = l.Unit?? string.Empty,
					RefRangeJSON = l.RefRangeJSON ?? string.Empty,
					Flag = l.Flag.ToString(),
					CollectedDate = l.CollectedDate,
					ReportedDate = l.ReportedDate,

					SourceURI = l.SourceURI ?? string.Empty,
					SubjectCode = subject?.SubjectCode ?? string.Empty,
					SubjectStatus = subject?.Status ?? string.Empty,
					StudyID = subject?.StudyID ?? 0,
					SiteID = subject?.SiteID ?? 0,
					EnrollmentDate = subject?.EnrollmentDate ?? DateTime.MinValue
				};
			});
		}

		public async Task<LabResultWithVisitValidationDto?>GetWithVisitValidationAsync(int labResId)
		{
			var lab = await _repo.GetByIdAsync(labResId);
			if (lab == null) return null;

	
			var completedVisits = await _visitHttpClient
				.GetCompletedVisitsBySubjectAsync(
					lab.SubjectID);

			var visit = completedVisits
				.FirstOrDefault(v => v.VisitID == lab.VisitID);

			if (visit == null)
			{
				visit = await _visitHttpClient
					.GetVisitByIdAsync(lab.VisitID);
			}

			var isCompleted = visit != null &&
				(visit.Status == "Completed" ||
				 visit.Status == "InProgress" ||
				 visit.Status == "Locked");

			var validationMessage = isCompleted
				? "Visit is completed. Lab result is valid."
				: visit == null
					? "Visit not found. Cannot validate."
					: $"Visit status is '{visit.Status}'. " +
					  "Lab result requires a Completed visit.";

			return new LabResultWithVisitValidationDto
			{
				// LabResult own fields
				LabResID = lab.Id,
				SubjectID = lab.SubjectID,
				VisitID = lab.VisitID,
				Analyte = lab.Analyte,
				Value = lab.Value,
				Units = lab.Unit ?? string.Empty,
				RefRangeJSON = lab.RefRangeJSON
								?? string.Empty,
				Flag = lab.Flag.ToString(),
				CollectedDate = lab.CollectedDate,
				ReportedDate = lab.ReportedDate,
				SourceURI = lab.SourceURI
								?? string.Empty,

				// Enriched from Visit
				VisitScheduledDate = visit?.ScheduledDate
									 ?? DateTime.MinValue,
				VisitActualDate = visit?.ActualDate,
				VisitOutcome = visit?.Outcome
									 ?? string.Empty,
				VisitStatus = visit?.Status
									 ?? string.Empty,

				// Validation
				IsVisitCompleted = isCompleted,
				ValidationMessage = validationMessage
			};
		}

	}
}
