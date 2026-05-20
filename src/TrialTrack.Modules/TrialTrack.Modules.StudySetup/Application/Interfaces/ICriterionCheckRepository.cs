using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface ICriterionCheckRepository
	{
		Task<IEnumerable<CriterionCheck>> GetAllAsync();
		Task<IEnumerable<CriterionCheck>> GetByScreeningIDAsync(int screeningId);
		Task<IEnumerable<CriterionCheck>> GetByRuleIDAsync(int ruleId);
		Task<CriterionCheck?> GetByIdAsync(int id);
		Task<CriterionCheck> CreateAsync(CriterionCheck criterionCheck);
		Task<CriterionCheck> UpdateAsync(CriterionCheck criterionCheck);
		Task<bool> DeleteAsync(int id);
	}
}
