using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface IPROEntryRefRepository
	{
		Task AddAsync(PROEntryRef entry);
		Task<IEnumerable<PROEntryRef>> GetBySubjectIdAsync(int subjectId);
		Task<IEnumerable<PROEntryRef>> GetByStatusAsync(ProEntryStatus status);
		Task<IEnumerable<PROEntryRef>> GetByScheduleIdAsync(int proschedid);
		Task<PROEntryRef> GetByIdAsync(int id);
		Task UpdateAsync(PROEntryRef entry);

		Task DeleteAsync(int id);
		Task<bool> EntryExistsAsync(int proschedid, DateTime date);

		Task SaveChangesAsync();

	}
}
