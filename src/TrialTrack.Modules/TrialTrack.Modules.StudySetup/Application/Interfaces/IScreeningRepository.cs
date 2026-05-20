using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IScreeningRepository
	{
		Task<IEnumerable<Screening>> GetAllAsync();
		Task<IEnumerable<Screening>> GetByStudyIDAsync(int studyId);
		Task<IEnumerable<Screening>> GetBySiteIDAsync(int siteId);
		Task<IEnumerable<Screening>> GetByCandidateIDAsync(int candidateId);
		Task<Screening?> GetByIdAsync(int id);
		Task<Screening> CreateAsync(Screening screening);
		Task<Screening> UpdateAsync(Screening screening);
		Task<bool> DeleteAsync(int id);
	}
}
