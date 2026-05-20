using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IVisitPlanService
    {
        Task<IEnumerable<VisitPlanDto>> GetAllAsync();
        Task<IEnumerable<VisitPlanDto>> GetAllScopedAsync(List<int>? scopedStudyIds);
        Task<IEnumerable<VisitPlanDto>> GetByStudyIDAsync(int studyId);
        Task<VisitPlanDto?> GetByIdAsync(int id);
        Task<VisitPlanDto> CreateAsync(CreateVisitPlanDto dto);
        Task<VisitPlanDto?> UpdateAsync(int id, UpdateVisitPlanDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
