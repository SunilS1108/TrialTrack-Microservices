using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
    public interface IStudyArmRepository
    {
        Task<IEnumerable<StudyArm>> GetAllAsync();
        Task<IEnumerable<StudyArm>> GetAllScopedAsync(List<int>? studyIds);
        Task<IEnumerable<StudyArm>> GetByStudyIDAsync(int studyId);
        Task<StudyArm?> GetByIdAsync(int id);
        Task<StudyArm> CreateAsync(StudyArm arm);
        Task<StudyArm> UpdateAsync(StudyArm arm);
        Task<bool> DeleteAsync(int id);
    }
}
