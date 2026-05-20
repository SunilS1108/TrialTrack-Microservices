using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface IStudyService
    {
        Task<IEnumerable<StudyDto>> GetAllAsync();
        Task<IEnumerable<StudyDto>> GetAllScopedAsync(List<int>? scopedStudyIds);
        Task<StudyDto?> GetByIdAsync(int id);
        Task<StudyDetailDto?> GetDetailByIdAsync(int id);  // US10
        Task<StudyDto?> GetByProtocolNoAsync(string protocolNo);
        Task<StudyDto> CreateAsync(CreateStudyDto dto);
        Task<StudyDto?> UpdateAsync(int id, UpdateStudyDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
