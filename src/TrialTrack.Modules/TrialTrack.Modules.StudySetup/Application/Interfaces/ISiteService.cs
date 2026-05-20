using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface ISiteService
    {
        Task<IEnumerable<SiteDto>> GetAllAsync();
        Task<IEnumerable<SiteDto>> GetAllScopedAsync(List<int>? scopedStudyIds, List<int>? scopedSiteIds);
        Task<IEnumerable<SiteDto>> GetByStudyIDAsync(int studyId);
        Task<SiteDto?> GetByIdAsync(int id);
        Task<SiteDto> CreateAsync(CreateSiteDto dto);
        Task<SiteDto?> UpdateAsync(int id, UpdateSiteDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
