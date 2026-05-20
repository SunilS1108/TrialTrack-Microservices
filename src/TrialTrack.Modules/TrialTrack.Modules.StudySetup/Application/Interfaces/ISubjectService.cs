using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Contracts.Subjects;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface ISubjectService
	{
		Task<IEnumerable<Subject>> GetSubjects(int studyId);
		Task<IEnumerable<Subject>> GetSubjects(int studyId, int siteId);
		Task<IEnumerable<Subject>> GetAllScopedAsync(List<int>? scopedStudyIds, List<int>? scopedSiteIds);
		Task<Subject?> GetSubject(int subjectId);
		Task Add(Subject subject);
		Task Update(Subject subject);
		Task<bool> Delete(int subjectId);
		Task<SubjectWithCandidateDto?> GetSubjectWithCandidateAsync(int subjectId);
		Task<Dictionary<int, int>> GetPiUserIdsForSubjectsAsync(List<int> subjectIds);
		Task<IEnumerable<SubjectDto>> GetAllAsync();
	}
}

