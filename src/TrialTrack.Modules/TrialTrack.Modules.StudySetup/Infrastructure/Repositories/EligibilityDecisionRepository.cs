using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{

	public class EligibilityDecisionRepository : IEligibilityDecisionRepository
	{
		private readonly StudySetupDbContext _context;

		public EligibilityDecisionRepository(StudySetupDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<EligibilityDecision>> GetAllAsync()
		{
			return await _context.EligibilityDecisions
				.AsNoTracking()
				.Include(e => e.Screening)
				.OrderByDescending(e => e.DecidedDate)
				.ToListAsync();
		}

		public async Task<EligibilityDecision?> GetByIdAsync(int id)
		{
			return await _context.EligibilityDecisions
				.AsNoTracking()
				.Include(e => e.Screening)
				.FirstOrDefaultAsync(e => e.Id == id);
		}

		public async Task<EligibilityDecision?> GetByScreeningIDAsync(int screeningId)
		{
			return await _context.EligibilityDecisions
				.AsNoTracking()
				.Include(e => e.Screening)
				.FirstOrDefaultAsync(e => e.ScreeningID == screeningId);
		}

		public async Task<EligibilityDecision> CreateAsync(EligibilityDecision decision)
		{
			_context.EligibilityDecisions.Add(decision);
			await _context.SaveChangesAsync();
			return decision;
		}

		public async Task<EligibilityDecision> UpdateAsync(EligibilityDecision decision)
		{
			_context.EligibilityDecisions.Update(decision);
			await _context.SaveChangesAsync();
			return decision;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var decision = await _context.EligibilityDecisions.FindAsync(id);
			if (decision == null) return false;
			_context.EligibilityDecisions.Remove(decision);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
