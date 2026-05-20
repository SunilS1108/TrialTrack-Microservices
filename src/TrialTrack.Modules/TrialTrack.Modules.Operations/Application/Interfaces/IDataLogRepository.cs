using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IDataLogRepository
    {
        Task<IEnumerable<DataLog>> GetAllAsync();
        Task<IEnumerable<DataLog>> GetByScopedSubjectIdsAsync(List<int> subjectIds);
        Task<IEnumerable<DataLog>> GetByVisitIDAsync(int visitId);
        Task<IEnumerable<DataLog>> GetFilteredAsync(DataLogFilterDto filter);
        Task<DataLog?> GetByIdAsync(int id);
        Task<DataLog> CreateAsync(DataLog log);
        Task<DataLog> UpdateAsync(DataLog log);
        Task<bool> DeleteAsync(int id);
    }
}
