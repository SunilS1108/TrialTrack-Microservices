using System;
using System.Collections.Generic;
using System.Text;

using TrialTrack.Contracts.Operations.Visit;

using TrialTrack.Contracts;

using TrialTrack.Modules.Operations.Application.DTOs;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IVisitService
    {
        Task<IEnumerable<VisitDto>> GetAllAsync();
        Task<IEnumerable<VisitDto>> GetAllScopedAsync(List<int>? scopedStudyIds, List<int>? scopedSiteIds);
        Task<IEnumerable<VisitDto>> GetBySubjectIDAsync(int subjectId);
        Task<IEnumerable<VisitDto>> GetFilteredAsync(VisitFilterDto filter); 
        Task<VisitDto?> GetByIdAsync(int id);
        Task<VisitDto> CreateAsync(CreateVisitDto dto);            
        Task<VisitDto?> UpdateStatusAsync(int id, VisitStatusTransitionDto dto); 
        Task<VisitDto?> UpdateAsync(int id, UpdateVisitDto dto);
        Task<bool> DeleteAsync(int id);

		Task<IEnumerable<VisitNotificationDto>> GetForNotificationsAsync();

	}
}
