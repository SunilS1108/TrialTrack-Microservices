using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface IPROScheduleRepository
	{
		// ✅ Create
		Task<int> AddAsync(PROSchedule schedule); // Returns new ID

		// ✅ Read
		Task<PROSchedule> GetByIdAsync(int proSchedId);
		Task<IEnumerable<PROSchedule>> GetBySubjectAsync(int subjectId);

		// ✅ NEW – Get all schedules (default ordered by CreatedDate)
		Task<IEnumerable<PROSchedule>> GetAllAsync();

		// ✅ NEW – Get schedules by input date
		Task<IEnumerable<PROSchedule>> GetByDateAsync(DateTime date);

		// ✅ NEW – Get schedules by status
		Task<IEnumerable<PROSchedule>> GetByStatusAsync(ProScheduleStatus status);

		// ✅ Update
		Task UpdateAsync(PROSchedule schedule);

		// ✅ Delete
		Task DeleteAsync(int proSchedId);

		// ✅ Background services
		Task<IEnumerable<PROSchedule>> GetActiveSchedulesAsync();

		// ✅ Unit of Work
		Task SaveChangesAsync();
	}
}