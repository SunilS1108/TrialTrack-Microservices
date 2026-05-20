using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
	public class DeviationRepository : IDeviationRepository
	{
		private readonly OperationsDbContext _context;

		public DeviationRepository(OperationsDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<Deviation>> GetAllAsync()
		{
			return await _context.Deviations
				.AsNoTracking()
				.OrderByDescending(d => d.Date)
				.ToListAsync();
		}

		public async Task<IEnumerable<Deviation>> GetBySubjectIDAsync(int subjectId)
		{
			return await _context.Deviations
				.AsNoTracking()
				.Where(d => d.SubjectID == subjectId)
				.OrderByDescending(d => d.Date)
				.ToListAsync();
		}

		public async Task<IEnumerable<Deviation>> GetByVisitIDAsync(int visitId)
		{
			return await _context.Deviations
				.AsNoTracking()
				.Where(d => d.VisitID == visitId)
				.OrderByDescending(d => d.Date)
				.ToListAsync();
		}

		public async Task<Deviation?> GetByIdAsync(int id)
		{
			return await _context.Deviations
				.AsNoTracking()
				.FirstOrDefaultAsync(d => d.Id == id);
		}

		public async Task<Deviation> CreateAsync(Deviation deviation)
		{
			_context.Deviations.Add(deviation);
			await _context.SaveChangesAsync();
			return deviation;
		}

		public async Task<Deviation> UpdateAsync(Deviation deviation)
		{
			_context.Deviations.Update(deviation);
			await _context.SaveChangesAsync();
			return deviation;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var deviation = await _context.Deviations.FindAsync(id);
			if (deviation == null) return false;
			_context.Deviations.Remove(deviation);
			await _context.SaveChangesAsync();
			return true;
		}
		// new — includes Visit for enriched response
		public async Task<IEnumerable<Deviation>> GetAllWithVisitAsync()
			=> await _context.Deviations
				.AsNoTracking()
				.Include(d => d.Visit)
				.OrderByDescending(d => d.Date)
				.ToListAsync();

		public async Task<Deviation?> GetByIdWithVisitAsync(int id)
			=> await _context.Deviations
				.AsNoTracking()
				.Include(d => d.Visit)
				.FirstOrDefaultAsync(d => d.Id == id);
	}
}
