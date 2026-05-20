using System;
using System.Collections.Generic;
using System.Text;

using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
namespace TrialTrack.Modules.Operations.Application.Interfaces
{
	public interface IDataQueryService
	{
		Task<IEnumerable<DataQueryDto>> GetAllAsync();
		Task<IEnumerable<DataQueryDto>> GetBySubjectIDAsync(int subjectId);
		Task<IEnumerable<DataQueryDto>> GetByVisitIDAsync(int visitId);
		Task<DataQueryDto?> GetByIdAsync(int id);
		Task<DataQueryDto> CreateAsync(CreateDataQueryDto dto);
		Task<DataQueryDto?> UpdateAsync(int id, UpdateDataQueryDto dto);
		Task<bool> DeleteAsync(int id);
		//for noti
		Task<IEnumerable<QueryNotificationDto>> GetForNotificationsAsync();

		// enriched with SubjectCode only
		Task<IEnumerable<DataQuerySubjectDto>> GetAllWithSubjectAsync();
		Task<DataQuerySubjectDto?> GetByIdWithSubjectAsync(int id);

		// enriched with SubjectCode + Visit data
		Task<IEnumerable<DataQueryVisitDto>> GetAllWithVisitAsync();
		Task<DataQueryVisitDto?> GetByIdWithVisitAsync(int id);
	}
}
