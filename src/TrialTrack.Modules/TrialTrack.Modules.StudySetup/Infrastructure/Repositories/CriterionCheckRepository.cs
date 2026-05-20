using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{

	public class CriterionCheckRepository : ICriterionCheckRepository
	{
		private readonly StudySetupDbContext _context;

		public CriterionCheckRepository(StudySetupDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<CriterionCheck>> GetAllAsync()
		{
			return await _context.CriterionChecks
				.AsNoTracking()
				.Include(c => c.Screening)
				.Include(c => c.EligibilityRule)
				.OrderByDescending(c => c.CheckedDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<CriterionCheck>> GetByScreeningIDAsync(int screeningId)
		{
			return await _context.CriterionChecks
				.AsNoTracking()
				.Where(c => c.ScreeningID == screeningId)
				.Include(c => c.EligibilityRule)
				.OrderByDescending(c => c.CheckedDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<CriterionCheck>> GetByRuleIDAsync(int ruleId)
		{
			return await _context.CriterionChecks
				.AsNoTracking()
				.Where(c => c.RuleID == ruleId)
				.Include(c => c.Screening)
				.OrderByDescending(c => c.CheckedDate)
				.ToListAsync();
		}

		public async Task<CriterionCheck?> GetByIdAsync(int id)
		{
			return await _context.CriterionChecks
				.AsNoTracking()
				.Include(c => c.Screening)
				.Include(c => c.EligibilityRule)
				.FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task<CriterionCheck> CreateAsync(CriterionCheck criterionCheck)
		{
			_context.CriterionChecks.Add(criterionCheck);
			await _context.SaveChangesAsync();
			return criterionCheck;
		}

		public async Task<CriterionCheck> UpdateAsync(CriterionCheck criterionCheck)
		{
			_context.CriterionChecks.Update(criterionCheck);
			await _context.SaveChangesAsync();
			return criterionCheck;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var check = await _context.CriterionChecks.FindAsync(id);
			if (check == null) return false;
			_context.CriterionChecks.Remove(check);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
