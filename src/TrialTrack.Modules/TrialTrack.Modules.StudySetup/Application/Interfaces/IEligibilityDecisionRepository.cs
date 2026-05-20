using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IEligibilityDecisionRepository
	{
		Task<IEnumerable<EligibilityDecision>> GetAllAsync();
		Task<EligibilityDecision?> GetByIdAsync(int id);
		Task<EligibilityDecision?> GetByScreeningIDAsync(int screeningId);
		Task<EligibilityDecision> CreateAsync(EligibilityDecision decision);
		Task<EligibilityDecision> UpdateAsync(EligibilityDecision decision);
		Task<bool> DeleteAsync(int id);
	}
}
