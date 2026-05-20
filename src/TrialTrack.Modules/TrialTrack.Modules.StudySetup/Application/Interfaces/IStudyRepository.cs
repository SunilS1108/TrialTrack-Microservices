using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface IStudyRepository
    {
        Task<IEnumerable<Study>> GetAllAsync();
        Task<IEnumerable<Study>> GetAllScopedAsync(List<int>? studyIds);
        Task<Study?> GetByIdAsync(int id);
        Task<Study?> GetByIdWithDetailsAsync(int id);
        Task<Study?> GetByProtocolNoAsync(string protocolNo);
        Task<bool> ProtocolNoExistsAsync(string protocolNo);
        Task<Study> CreateAsync(Study study);
        Task<Study> UpdateAsync(Study study);
        Task<bool> DeleteAsync(int id);
    }
}
