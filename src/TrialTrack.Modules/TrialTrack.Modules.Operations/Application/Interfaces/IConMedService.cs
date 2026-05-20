using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IConMedService
    {
        Task<ConMed> CreateAsync(ConMedDTO.ConMedCreateRequest request);
        Task<ConMed?> GetByIdAsync(int id);
		Task<IEnumerable<ConMed>> GetBySubjectAsync(int subjectId);
		Task<IEnumerable<ConMed>> GetAllAsync();
		Task<IEnumerable<ConMedSubjectDto>> GetAllWithSubjectAsync();
		Task UpdateAsync(int id, ConMedDTO.ConMedUpdateRequest request);
        Task DeleteAsync(int id);
	}
}
