using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface ILabResultService
    {
        Task<LabResult> CreateAsync(LabResultDTO.LabResultCreateRequest request);
        Task<LabResult?> GetByIdAsync(int id);
        Task<IEnumerable<LabResult>> GetBySubjectAsync(int subjectId);
        Task<IEnumerable<LabResult>> GetAllAsync();
		Task UpdateAsync(int id, LabResultDTO.LabResultUpdateRequest request);
        Task DeleteAsync(int id);
        Task<IEnumerable<LabResultSubjectDto>> GetAllWithSubjectAsync();
		Task<LabResultVisitDto?> GetByIdWithVisitAsync(int id);

		Task<IEnumerable<LabResultByStudySiteDto>> GetByStudyAndSiteAsync(int studyId, int siteId);

		Task<LabResultWithVisitValidationDto?>GetWithVisitValidationAsync(int Id);

	}
}
