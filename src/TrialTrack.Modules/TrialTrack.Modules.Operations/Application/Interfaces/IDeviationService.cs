using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
	public interface IDeviationService
	{
		Task<IEnumerable<DeviationDto>> GetAllAsync();
		Task<IEnumerable<DeviationDto>> GetBySubjectIDAsync(int subjectId);
		Task<IEnumerable<DeviationDto>> GetByVisitIDAsync(int visitId);
		Task<DeviationDto?> GetByIdAsync(int id);
		Task<DeviationDto> CreateAsync(CreateDeviationDto dto);
		Task<DeviationDto?> UpdateAsync(int id, UpdateDeviationDto dto);
		Task<bool> DeleteAsync(int id);
		Task<IEnumerable<DeviationSubjectDto>> GetAllWithSubjectAsync();
		Task<DeviationSubjectDto?> GetByIdWithSubjectAsync(int id);
		Task<IEnumerable<DeviationVisitDto>> GetAllWithVisitAsync();
		Task<DeviationVisitDto?> GetByIdWithVisitAsync(int id);
	}
}
