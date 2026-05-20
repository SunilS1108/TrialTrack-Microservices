using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface IPROEntryRefService
	{
		Task<int> SubmitProEntryAsync(int proScheduleId, string instrument, ProFrequency frequency, string rawDataJson);
		Task<IEnumerable<PROEntryRef>> GetEntriesBySubjectAsync(int subjectId);
		Task<PROEntryRef> GetEntryDetailsAsync(int entryId);
		Task UpdateEntryAsync(int entryId, UpdateProEntryRefDto dto); // ← new
		Task DeleteEntryAsync(int entryId);
		Task<IEnumerable<PROEntryRef>> GetEntriesByStatusAsync(ProEntryStatus status);
		Task<IEnumerable<PROEntryRef>> GetEntriesByScheduleAsync(int proScheduleId);
		Task<decimal> GetComplianceRateAsync(int proScheduleId);
		Task<List<DateTime>> GetMissingDatesAsync(int proScheduleId);
	}
}