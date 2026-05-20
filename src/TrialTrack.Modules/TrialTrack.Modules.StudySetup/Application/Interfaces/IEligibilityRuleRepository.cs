using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface IEligibilityRuleRepository
    {
        Task<IEnumerable<EligibilityRule>> GetAllAsync();
        Task<IEnumerable<EligibilityRule>> GetAllScopedAsync(List<int>? studyIds);
        Task<IEnumerable<EligibilityRule>> GetByStudyIDAsync(int studyId);
        Task<EligibilityRule?> GetByIdAsync(int id);
        Task<EligibilityRule> CreateAsync(EligibilityRule rule);
        Task<EligibilityRule> UpdateAsync(EligibilityRule rule);
        Task<bool> DeleteAsync(int id);
    }
}
