using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Repositories
{
	public class TrialReportRepository : ITrialReportRepository
	{
		private readonly MonitoringDbContext _context;

		public TrialReportRepository(MonitoringDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<TrialReport>> GetAllAsync()
		{
			return await _context.TrialReports
				.AsNoTracking()
				.OrderByDescending(r => r.GeneratedDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<TrialReport>> GetByScopeAsync(string scope)
		{
			return await _context.TrialReports
				.AsNoTracking()
				.Where(r => r.Scope == scope)
				.OrderByDescending(r => r.GeneratedDate)
				.ToListAsync();
		}

		public async Task<TrialReport?> GetByIdAsync(int id)
		{
			return await _context.TrialReports
				.AsNoTracking()
				.FirstOrDefaultAsync(r => r.Id == id);
		}

		public async Task<TrialReport> CreateAsync(TrialReport report)
		{
			_context.TrialReports.Add(report);
			await _context.SaveChangesAsync();
			return report;
		}

		public async Task<TrialReport> UpdateAsync(TrialReport report)
		{
			_context.TrialReports.Update(report);
			await _context.SaveChangesAsync();
			return report;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var report = await _context.TrialReports.FindAsync(id);
			if (report == null) return false;
			_context.TrialReports.Remove(report);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
