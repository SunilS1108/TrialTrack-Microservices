using System;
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
	public class SAEReportService : ISAEReportService
	{
		private readonly ISAEReportRepository _repo;
		private readonly IAdverseEventRepository _aeRepo;
		private readonly EnrollmentHttpClient _enrollmentHttpClient;

		public SAEReportService(ISAEReportRepository repo, IAdverseEventRepository aeRepo, EnrollmentHttpClient enrollmentHttpClient)
		{
			_repo = repo;
			_aeRepo = aeRepo;
			_enrollmentHttpClient = enrollmentHttpClient;
		}

		public async Task<SAEReport> CreateAsync(SAEReportDTO.SAEReportCreateRequest request)
		{
			var entity = new SAEReport
			{
				AEID = request.AEID,
				ReportedDate = request.ReportedDate,
				ReporterUserID = request.ReporterUserID,
				RegulatoryRef = request.RegulatoryRef,
				ActionsTaken = request.ActionsTaken,
				Status = request.Status
			};

			return await _repo.AddAsync(entity);
		}

		public Task DeleteAsync(int id)
		{
			return _repo.DeleteAsync(id);
		}

		public Task<IEnumerable<SAEReport>> GetAllAsync()
		{
			return _repo.GetAllAsync();
		}

		public Task<SAEReport?> GetByIdAsync(int id)
		{
			return _repo.GetByIdAsync(id);
		}

		public async Task UpdateAsync(int id, SAEReportDTO.SAEReportUpdateRequest request)
		{
			var ent = await _repo.GetByIdAsync(id);
			if (ent == null) return;

			ent.AEID = request.AEID;
			ent.ReportedDate = request.ReportedDate;
			ent.ReporterUserID = request.ReporterUserID;
			ent.RegulatoryRef = request.RegulatoryRef;
			ent.ActionsTaken = request.ActionsTaken;
			ent.Status = request.Status;

			ent.UpdatedAt = System.DateTime.UtcNow;
			await _repo.UpdateAsync(ent);
		}

		public async Task<IEnumerable<SAEReportSubjectDto>> GetAllWithSubjectAsync()
		{
			// 1. Get all SAEReport records from OperationsDb
			var saeReports = await _repo.GetAllAsync();

			// 2. Get corresponding AdverseEvent records to retrieve SubjectID
			var adverseEvents = await _aeRepo.GetAllAsync();
			var aeDict = adverseEvents.ToDictionary(ae => ae.Id);

			// 3. Fetch each unique Subject from StudySetup in parallel
			var subjectIds = saeReports
				.Where(sr => aeDict.ContainsKey(sr.AEID))
				.Select(sr => aeDict[sr.AEID].SubjectID)
				.Distinct();
			var subjects = await _enrollmentHttpClient.GetSubjectsForIdsAsync(subjectIds);

			// 4. Merge in memory
			return saeReports
				.Where(sr => aeDict.ContainsKey(sr.AEID))
				.Select(sr =>
				{
					var ae = aeDict[sr.AEID];
					subjects.TryGetValue(ae.SubjectID, out var subject);
					return new SAEReportSubjectDto
					{
						SAEReportID = sr.Id,
						AEID = sr.AEID,
						SubjectID = ae.SubjectID,
						SubjectCode = subject?.SubjectCode ?? "Unknown",
						SubjectStatus = subject?.Status ?? "Unknown",
						ReportedDate = sr.ReportedDate,
						ReporterUserID = sr.ReporterUserID,
						RegulatoryRef = sr.RegulatoryRef,
						ActionsTaken = sr.ActionsTaken,
						Status = sr.Status.ToString(),
						CreatedAt = sr.CreatedAt,
						UpdatedAt = sr.UpdatedAt
					};
				});
		}

		public async Task<IEnumerable<SAEReportStudySiteDto>>GetAllWithStudyAndSiteAsync(int aeId)
		{
			// Step 1 — get SAE reports from OperationsDb
			// CHANGE — filter by aeId instead of GetAllAsync
			var saes = (await _repo.GetAllAsync())
				.Where(s => s.AEID == aeId)
				.ToList();
			// ↑ only this line changed
			// rest of the method stays exactly the same

			if (saes.Count == 0)
				return Enumerable
					.Empty<SAEReportStudySiteDto>();

			// Step 2 — get AEIDs from SAE reports
			var aeIds = saes
				.Select(s => s.AEID)
				.Distinct()
				.ToList();

			// Step 3 — fetch AEs from OperationsDb
			var aes = await _aeRepo
				.GetByIdsAsync(aeIds);

			var aeLookup = aes
				.ToDictionary(a => a.Id);

			// Step 4 — get SubjectIDs from AEs
			var subjectIds = aes
				.Select(a => a.SubjectID)
				.Distinct()
				.ToList();

			// Step 5 — call StudySetup service
			var subjectDict = await _enrollmentHttpClient
				.GetSubjectsForIdsAsync(subjectIds);

			// Step 6 — get distinct StudyIDs and SiteIDs
			var studyIds = subjectDict.Values
				.Select(s => s.StudyID)
				.Distinct()
				.ToList();

			var siteIds = subjectDict.Values
				.Select(s => s.SiteID)
				.Distinct()
				.ToList();

			// Step 7 — fetch Studies in parallel
			var studyTasks = studyIds.Select(async id =>
				(id,
				 study: await _enrollmentHttpClient
					 .GetStudyByIdAsync(id)));

			var studyResults =
				await Task.WhenAll(studyTasks);

			var studyLookup = studyResults
				.Where(r => r.study != null)
				.ToDictionary(r => r.id, r => r.study!);

			// Step 8 — fetch Sites in parallel
			var siteTasks = siteIds.Select(async id =>
				(id,
				 site: await _enrollmentHttpClient
					 .GetSiteByIdAsync(id)));

			var siteResults =
				await Task.WhenAll(siteTasks);

			var siteLookup = siteResults
				.Where(r => r.site != null)
				.ToDictionary(r => r.id, r => r.site!);

			// Step 9 — merge everything in memory
			// no changes here
			return saes.Select(s =>
			{
				aeLookup.TryGetValue(
					s.AEID, out var ae);

				var subjectId = ae?.SubjectID ?? 0;
				subjectDict.TryGetValue(
					subjectId, out var subject);

				var studyId = subject?.StudyID ?? 0;
				studyLookup.TryGetValue(
					studyId, out var study);

				var siteId = subject?.SiteID ?? 0;
				siteLookup.TryGetValue(
					siteId, out var site);

				return new SAEReportStudySiteDto
				{
					SAEID = s.Id,
					AEID = s.AEID,
					SubjectID = ae?.SubjectID ?? 0,
					ReportedDate = s.ReportedDate,
					ReporterUserID = s.ReporterUserID,
					RegulatoryRef = s.RegulatoryRef
									  ?? string.Empty,
					ActionsTaken = s.ActionsTaken
									  ?? string.Empty,
					Status = s.Status.ToString(),

					StudyID = studyId,
					ProtocolNo = study?.ProtocolNo
									  ?? string.Empty,
					StudyTitle = study?.Title
									  ?? string.Empty,
					StudyStatus = study?.Status
									  ?? string.Empty,

					SiteID = siteId,
					SiteCode = site?.SiteCode
									  ?? string.Empty,
					SiteName = site?.Name
									  ?? string.Empty,
					SiteStatus = site?.Status
									  ?? string.Empty
				};
			});
		}
	}
}
