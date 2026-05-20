using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Contracts.Subjects;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
	public class SubjectService : ISubjectService
	{
		private readonly ISubjectRepository _repository;
		private readonly RecruitmentHttpClient _recruitmentClient;

		public SubjectService(
			ISubjectRepository repository,
			RecruitmentHttpClient recruitmentClient)
		{
			_repository = repository;
			_recruitmentClient = recruitmentClient;
		}

		public async Task<IEnumerable<Subject>> GetSubjects(int studyId)
			=> await _repository.GetByStudy(studyId);

		public async Task<IEnumerable<Subject>> GetAllScopedAsync(
			List<int>? scopedStudyIds, List<int>? scopedSiteIds)
			=> await _repository.GetAllScopedAsync(scopedStudyIds, scopedSiteIds);

		public async Task<IEnumerable<Subject>> GetSubjects(int studyId, int siteId)
			=> await _repository.GetByStudyAndSite(studyId, siteId);

		public async Task<Subject?> GetSubject(int subjectId)
			=> await _repository.GetById(subjectId);

		public async Task Add(Subject subject)
		{
			subject.CreatedAt = DateTime.UtcNow;
			await _repository.Add(subject);
		}

		public async Task Update(Subject subject)
		{
			var existing = await _repository.GetById(subject.Id);
			if (existing == null)
				throw new InvalidOperationException($"Subject with ID '{subject.Id}' not found.");

			existing.SiteID = subject.SiteID;
			existing.SubjectCode = subject.SubjectCode;
			existing.EnrollmentDate = subject.EnrollmentDate;
			existing.Status = subject.Status;
			existing.UpdatedAt = DateTime.UtcNow;

			await _repository.Update(existing);
		}

		public async Task<bool> Delete(int subjectId)
		{
			var deleted = await _repository.Delete(subjectId);
			if (!deleted)
				throw new InvalidOperationException($"Subject with ID '{subjectId}' not found.");
			return deleted;
		}

		public async Task<SubjectWithCandidateDto?> GetSubjectWithCandidateAsync(int subjectId)
		{
			var subject = await _repository.GetById(subjectId);
			if (subject == null) return null;

			var candidate = await _recruitmentClient.GetCandidateSimpleAsync(subject.CandidateID);

			return new SubjectWithCandidateDto
			{
				SubjectID = subject.Id,
				SubjectCode = subject.SubjectCode,
				CandidateID = subject.CandidateID,
				CandidateName = candidate?.Name ?? "Unknown",
				StudyID = subject.StudyID,
				EnrollmentDate = subject.EnrollmentDate.ToString(),
				Status = subject.Status.ToString()
			};
		}

		public async Task<Dictionary<int, int>> GetPiUserIdsForSubjectsAsync(List<int> subjectIds)
		{
			if (subjectIds == null || !subjectIds.Any())
				return new Dictionary<int, int>();

			return await _repository.GetPiUserIdsForSubjectsAsync(subjectIds);
		}

		public async Task<IEnumerable<SubjectDto>> GetAllAsync()
		{
			var subjects = await _repository.GetAllAsync();
			return subjects.Select(s => new SubjectDto
			{
				Id = s.Id,
				SubjectID = s.Id,
				StudyID = s.StudyID,
				SiteID = s.SiteID,
				CandidateID = s.CandidateID,
				SubjectCode = s.SubjectCode,
				EnrollmentDate = s.EnrollmentDate,
				Status = s.Status.ToString()
			});
		}
	}
}