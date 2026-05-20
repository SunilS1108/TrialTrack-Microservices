using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts;
using TrialTrack.Modules.StudySetup.Application.DTOs;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface ICriterionCheckService
	{
		Task<IEnumerable<CriterionCheckDto>> GetAllAsync();
		Task<IEnumerable<CriterionCheckDto>> GetByScreeningIDAsync(int screeningId);
		Task<IEnumerable<CriterionCheckDto>> GetByRuleIDAsync(int ruleId);
		Task<CriterionCheckDto?> GetByIdAsync(int id);
		Task<CriterionCheckDto> CreateAsync(CreateCriterionCheckDto dto);
		Task<CriterionCheckDto?> UpdateAsync(int id, UpdateCriterionCheckDto dto);
		Task<bool> DeleteAsync(int id);
		Task<IEnumerable<CriterionCheckWithRuleDto>>GetCriterionChecksWithRulesAsync(int screeningId);
		Task<CriterionCheckWithRuleDto?>GetCriterionCheckWithRuleAsync(int checkId);
	}
}
