using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Contracts.Operations.Visit;

using TrialTrack.Contracts;

using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IAdverseEventService
    {
        Task<AdverseEvent> CreateAsync(AdverseEventDTO.AdverseEventCreateRequest request);
        Task<AdverseEvent?> GetByIdAsync(int id);
        Task<IEnumerable<AdverseEvent>> GetBySubjectAsync(int subjectId);
        Task<IEnumerable<AdverseEvent>> GetAllAsync();
        Task UpdateAsync(int id, AdverseEventDTO.AdverseEventUpdateRequest request);
        Task DeleteAsync(int id);


		//for noti
		Task<IEnumerable<AEFollowUpNotificationDto>> GetFollowUpDueAsync();

        Task<IEnumerable<AdverseEventSubjectDto>> GetAllWithSubjectAsync();

		Task<AEWithVisitValidationDto?>GetWithVisitValidationAsync(int aeId);
	}
}
