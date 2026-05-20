using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Contracts;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface IVisitRepository
    {
        Task<IEnumerable<Visit>> GetAllAsync();
        Task<IEnumerable<Visit>> GetBySubjectIdsAsync(List<int> subjectIds);
        Task<IEnumerable<Visit>> GetBySubjectIDAsync(int subjectId);
        Task<IEnumerable<Visit>> GetFilteredAsync(VisitFilterDto filter);
        Task<Visit?> GetByIdAsync(int id);
        Task<Visit?> GetByIdWithDetailsAsync(int id);
        Task<Visit> CreateAsync(Visit visit);
        Task<Visit> UpdateAsync(Visit visit);
        Task<bool> DeleteAsync(int id);
	}
}
