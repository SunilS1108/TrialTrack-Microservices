using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IDataLogService
    {
        Task<IEnumerable<DataLogDto>> GetAllAsync();
        Task<IEnumerable<DataLogDto>> GetAllScopedAsync(List<int>? scopedStudyIds, List<int>? scopedSiteIds);
        Task<IEnumerable<DataLogDto>> GetByVisitIDAsync(int visitId);
        Task<IEnumerable<DataLogDto>> GetFilteredAsync(DataLogFilterDto filter); 
        Task<DataLogDto?> GetByIdAsync(int id);
        Task<DataLogDto> CreateAsync(CreateDataLogDto dto);        
        Task<DataLogDto?> UpdateStatusAsync(int id, DataLogStatusTransitionDto dto); 
        Task<DataLogDto?> UpdateAsync(int id, UpdateDataLogDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
