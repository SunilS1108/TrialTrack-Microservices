using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IAdverseEventRepository
    {
        Task<AdverseEvent> AddAsync(AdverseEvent entity);
        Task<AdverseEvent?> GetByIdAsync(int id);

		Task<IEnumerable<AdverseEvent>> GetByIdsAsync(List<int> aeIds);
		Task<IEnumerable<AdverseEvent>> GetBySubjectAsync(int subjectId);
        Task<IEnumerable<AdverseEvent>> GetAllAsync();
        Task UpdateAsync(AdverseEvent entity);
        Task DeleteAsync(int id);
    }
}
