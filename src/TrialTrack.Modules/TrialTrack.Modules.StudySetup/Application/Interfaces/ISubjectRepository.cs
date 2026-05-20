using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface ISubjectRepository
	{
		Task<Subject?> GetById(int subjectId);
		Task<IEnumerable<Subject>> GetByStudy(int studyId);
		Task<IEnumerable<Subject>> GetByStudyAndSite(int studyId, int siteId);
		Task<IEnumerable<Subject>> GetAllScopedAsync(List<int>? studyIds, List<int>? siteIds);
		Task Add(Subject subject);
		Task Update(Subject subject);
		Task<bool> Delete(int subjectId);
		Task<Dictionary<int, int>> GetPiUserIdsForSubjectsAsync(List<int> subjectIds);
		Task<IEnumerable<Subject>> GetAllAsync();
	}
}