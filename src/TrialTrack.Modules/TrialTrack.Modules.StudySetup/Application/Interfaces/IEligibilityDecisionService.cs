using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IEligibilityDecisionService
	{
		Task<IEnumerable<EligibilityDecisionDto>> GetAllAsync();
		Task<EligibilityDecisionDto?> GetByIdAsync(int id);
		Task<EligibilityDecisionDto?> GetByScreeningIDAsync(int screeningId);
		Task<EligibilityDecisionDto> CreateAsync(CreateEligibilityDecisionDto dto);
		Task<EligibilityDecisionDto?> UpdateAsync(int id, UpdateEligibilityDecisionDto dto);
		Task<bool> DeleteAsync(int id);
	}
}
