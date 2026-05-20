using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface ILabResultRepository
    {
        Task<LabResult> AddAsync(LabResult entity);
        Task<LabResult?> GetByIdAsync(int id);
        Task<IEnumerable<LabResult>> GetBySubjectAsync(int subjectId);

		Task<IEnumerable<LabResult>> GetBySubjectIdsAsync(List<int> subjectIds);
		Task<IEnumerable<LabResult>> GetAllAsync();
        Task UpdateAsync(LabResult entity);
        Task DeleteAsync(int id);
    }
}
