using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface IStudyArmService
    {
        Task<IEnumerable<StudyArmDto>> GetAllAsync();
        Task<IEnumerable<StudyArmDto>> GetAllScopedAsync(List<int>? scopedStudyIds);
        Task<IEnumerable<StudyArmDto>> GetByStudyIDAsync(int studyId);
        Task<StudyArmDto?> GetByIdAsync(int id);
        Task<StudyArmDto> CreateAsync(CreateStudyArmDto dto);
        Task<StudyArmDto?> UpdateAsync(int id, UpdateStudyArmDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
