using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface ISiteRepository
    {
        Task<IEnumerable<Site>> GetAllAsync();
        Task<IEnumerable<Site>> GetAllScopedAsync(List<int>? studyIds, List<int>? siteIds);
        Task<IEnumerable<Site>> GetByStudyIDAsync(int studyId);
        Task<Site?> GetByIdAsync(int id);
        Task<Site?> GetBySiteCodeAsync(string siteCode);
        Task<Site> CreateAsync(Site site);
        Task<Site> UpdateAsync(Site site);
        Task<bool> DeleteAsync(int id);
    }
}
