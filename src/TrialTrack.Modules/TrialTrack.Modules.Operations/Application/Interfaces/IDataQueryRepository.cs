using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
	public interface IDataQueryRepository
	{
		Task<IEnumerable<DataQuery>> GetAllAsync();
		Task<IEnumerable<DataQuery>> GetBySubjectIDAsync(int subjectId);
		Task<IEnumerable<DataQuery>> GetByVisitIDAsync(int visitId);
		Task<DataQuery?> GetByIdAsync(int id);
		Task<DataQuery> CreateAsync(DataQuery dataQuery);
		Task<DataQuery> UpdateAsync(DataQuery dataQuery);
		Task<bool> DeleteAsync(int id);
		// new — includes Visit
		Task<IEnumerable<DataQuery>> GetAllWithVisitAsync();
		Task<DataQuery?> GetByIdWithVisitAsync(int id);
	}
}
