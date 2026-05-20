using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IVisitPlanRepository
    {
        Task<IEnumerable<VisitPlan>> GetAllAsync();
        Task<IEnumerable<VisitPlan>> GetAllScopedAsync(List<int>? studyIds);
        Task<IEnumerable<VisitPlan>> GetByStudyIDAsync(int studyId);
        Task<VisitPlan?> GetByIdAsync(int id);
        Task<VisitPlan> CreateAsync(VisitPlan plan);
        Task<VisitPlan> UpdateAsync(VisitPlan plan);
        Task<bool> DeleteAsync(int id);
    }
}
