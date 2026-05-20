using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Repositories
{
	public class PROScheduleRepository : IPROScheduleRepository
	{
		private readonly MonitoringDbContext _context;

		public PROScheduleRepository(MonitoringDbContext context)
		{
			_context = context;
		}

		// ✅ 1. GET ALL ProSchedules (default listing, ordered by StartDate)
		public async Task<IEnumerable<PROSchedule>> GetAllAsync()
		{
			return await _context.PROSchedules
				.OrderByDescending(s => s.StartDate)
				.ToListAsync();
		}

		// ✅ 2. GET ProSchedules by Subject ID
		public async Task<IEnumerable<PROSchedule>> GetBySubjectAsync(int subjectId)
		{
			return await _context.PROSchedules
				.Where(s => s.SubjectID == subjectId)
				.OrderByDescending(s => s.StartDate)
				.ToListAsync();
		}

		// ✅ 3. GET ProSchedules by Input Date (date within Start–End range)
		public async Task<IEnumerable<PROSchedule>> GetByDateAsync(DateTime date)
		{
			var selectedDate = date.Date;

			return await _context.PROSchedules
				.Where(s =>
					s.StartDate.Date <= selectedDate &&
					s.EndDate.Date >= selectedDate
				)
				.OrderByDescending(s => s.StartDate)
				.ToListAsync();
		}

		// ✅ 4. GET ProSchedules by Status
		public async Task<IEnumerable<PROSchedule>> GetByStatusAsync(ProScheduleStatus status)
		{
			return await _context.PROSchedules
				.Where(s => s.Status == status)
				.OrderByDescending(s => s.StartDate)
				.ToListAsync();
		}

		// ✅ 5. GET ProSchedule by Schedule ID (details)
		public async Task<PROSchedule> GetByIdAsync(int proSchedId)
		{
			var schedule = await _context.PROSchedules
				.FirstOrDefaultAsync(s => s.Id == proSchedId);

			if (schedule == null)
				throw new KeyNotFoundException($"Schedule with ID {proSchedId} not found");

			return schedule;
		}

		// ✅ CREATE ProSchedule
		public async Task<int> AddAsync(PROSchedule schedule)
		{
			await _context.PROSchedules.AddAsync(schedule);
			await _context.SaveChangesAsync();
			return schedule.Id;
		}

		// ✅ UPDATE ProSchedule
		public async Task UpdateAsync(PROSchedule schedule)
		{
			_context.PROSchedules.Update(schedule);
			await _context.SaveChangesAsync();
		}

		// ✅ DELETE ProSchedule
		public async Task DeleteAsync(int proSchedId)
		{
			var schedule = await _context.PROSchedules.FindAsync(proSchedId);
			if (schedule != null)
			{
				_context.PROSchedules.Remove(schedule);
				await _context.SaveChangesAsync();
			}
		}

		// ✅ Background / Robot usage – Active schedules
		public async Task<IEnumerable<PROSchedule>> GetActiveSchedulesAsync()
		{
			return await _context.PROSchedules
				.Where(s => s.Status == ProScheduleStatus.Missing)
				.ToListAsync();
		}

		// ✅ Explicit SaveChanges (for batch / background processing)
		public async Task SaveChangesAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}