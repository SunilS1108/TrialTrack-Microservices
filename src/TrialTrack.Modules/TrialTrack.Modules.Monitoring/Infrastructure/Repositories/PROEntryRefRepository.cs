using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; // Added for Task
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;
using Microsoft.EntityFrameworkCore;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Repositories
{
	public class PROEntryRefRepository : IPROEntryRefRepository
	{
		private readonly MonitoringDbContext _context;

		public PROEntryRefRepository(MonitoringDbContext context)
		{
			_context = context;
		}

		public async Task AddAsync(PROEntryRef entry)
		{
			await _context.PROEntryRefs.AddAsync(entry);
			await _context.SaveChangesAsync();
		}

		// Fixed typo: GetBySUbjectIdAsysnc -> GetBySubjectIdAsync
		public async Task<IEnumerable<PROEntryRef>> GetBySubjectIdAsync(int subjectId)
		{
			return await _context.PROEntryRefs
				.Where(e => e.PROSchedule.SubjectID == subjectId)
				.ToListAsync();
		}

		public async Task<IEnumerable<PROEntryRef>> GetByStatusAsync(ProEntryStatus status)
		{
			return await _context.PROEntryRefs
				.Where(e => e.Status == status)
				.ToListAsync();
		}

		// Fixed typo: GetBYScheduleId -> GetByScheduleIdAsync
		public async Task<IEnumerable<PROEntryRef>> GetByScheduleIdAsync(int proschedid)
		{
			return await _context.PROEntryRefs
				.Where(e => e.ProSchedID == proschedid)
				.ToListAsync();
		}

		public async Task<PROEntryRef> GetByIdAsync(int id)
		{
			var ent = await _context.PROEntryRefs
				.FirstOrDefaultAsync(e => e.Id == id);

			if (ent == null)
			{
				throw new ArgumentException($"Entry with ID {id} not found.");
			}
			return ent;
		}

		public async Task UpdateAsync(PROEntryRef entry)
		{
			_context.PROEntryRefs.Update(entry);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var entry = await _context.PROEntryRefs.FindAsync(id);
			if (entry != null)
			{
				_context.PROEntryRefs.Remove(entry);
				await _context.SaveChangesAsync();
			}
		}

		public async Task<bool> EntryExistsAsync(int proschedid, DateTime date)
		{
			// Good implementation! Using .Date ensures we compare days, not timestamps.
			return await _context.PROEntryRefs
				.AnyAsync(e => e.ProSchedID == proschedid && e.OccurrenceDate.Date == date.Date);
		}

		public async Task SaveChangesAsync()        // ← new
		   => await _context.SaveChangesAsync();
	}
}