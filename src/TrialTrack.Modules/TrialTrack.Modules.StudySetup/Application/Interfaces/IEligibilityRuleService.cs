using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface IEligibilityRuleService
    {
        Task<IEnumerable<EligibilityRuleDto>> GetAllAsync();
        Task<IEnumerable<EligibilityRuleDto>> GetAllScopedAsync(List<int>? scopedStudyIds);
        Task<IEnumerable<EligibilityRuleDto>> GetByStudyIDAsync(int studyId);
        Task<EligibilityRuleDto?> GetByIdAsync(int id);
        Task<EligibilityRuleDto> CreateAsync(CreateEligibilityRuleDto dto);
        Task<EligibilityRuleDto?> UpdateAsync(int id, UpdateEligibilityRuleDto dto);
        Task<bool> DeleteAsync(int id);
    }

}
