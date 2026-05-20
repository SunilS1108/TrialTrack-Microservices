using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{

    public class EligibilityRuleRepository : IEligibilityRuleRepository
    {
        private readonly StudySetupDbContext _context;

        public EligibilityRuleRepository(StudySetupDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EligibilityRule>> GetAllAsync()
            => await _context.EligibilityRules.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<EligibilityRule>> GetAllScopedAsync(List<int>? studyIds)
        {
            var q = _context.EligibilityRules.AsNoTracking().AsQueryable();
            if (studyIds != null)
            {
                if (studyIds.Count == 0) return Enumerable.Empty<EligibilityRule>();
                q = q.Where(r => studyIds.Contains(r.StudyID));
            }
            return await q.ToListAsync();
        }

        public async Task<IEnumerable<EligibilityRule>> GetByStudyIDAsync(int studyId)
            => await _context.EligibilityRules
                .AsNoTracking()
                .Where(r => r.StudyID == studyId)
                .ToListAsync();

        public async Task<EligibilityRule?> GetByIdAsync(int id)
            => await _context.EligibilityRules
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

        public async Task<EligibilityRule> CreateAsync(EligibilityRule rule)
        {
            _context.EligibilityRules.Add(rule);
            await _context.SaveChangesAsync();
            return rule;
        }

        public async Task<EligibilityRule> UpdateAsync(EligibilityRule rule)
        {
            _context.EligibilityRules.Update(rule);
            await _context.SaveChangesAsync();
            return rule;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.EligibilityRules.FindAsync(id);
            if (item == null) return false;
            _context.EligibilityRules.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
