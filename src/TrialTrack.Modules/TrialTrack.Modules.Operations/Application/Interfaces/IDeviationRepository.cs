using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
	public interface IDeviationRepository
	{
		Task<IEnumerable<Deviation>> GetAllAsync();
		Task<IEnumerable<Deviation>> GetBySubjectIDAsync(int subjectId);
		Task<IEnumerable<Deviation>> GetByVisitIDAsync(int visitId);
		Task<Deviation?> GetByIdAsync(int id);
		Task<Deviation> CreateAsync(Deviation deviation);
		Task<Deviation> UpdateAsync(Deviation deviation);
		Task<bool> DeleteAsync(int id);
		Task<IEnumerable<Deviation>> GetAllWithVisitAsync();
		Task<Deviation?> GetByIdWithVisitAsync(int id);
	}
}
