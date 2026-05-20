using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IConMedRepository
    {
        Task<ConMed> AddAsync(ConMed entity);
        Task<ConMed?> GetByIdAsync(int id);
        Task<IEnumerable<ConMed>> GetBySubjectAsync(int subjectId);
        Task<IEnumerable<ConMed>> GetAllAsync();
        Task UpdateAsync(ConMed entity);
        Task DeleteAsync(int id);
    }
}
