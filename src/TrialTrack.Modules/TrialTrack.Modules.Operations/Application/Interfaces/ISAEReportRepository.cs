using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface ISAEReportRepository
    {
        Task<SAEReport> AddAsync(SAEReport entity);
        Task<SAEReport?> GetByIdAsync(int id);
        Task<IEnumerable<SAEReport>> GetAllAsync();
        Task UpdateAsync(SAEReport entity);
        Task DeleteAsync(int id);
    }
}
