using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
    public class VisitPlanRepository : IVisitPlanRepository
    {
        private readonly OperationsDbContext _context;

        public VisitPlanRepository(OperationsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VisitPlan>> GetAllAsync()
            => await _context.VisitPlans.AsNoTracking().OrderBy(v => v.StudyID).ToListAsync();

        public async Task<IEnumerable<VisitPlan>> GetAllScopedAsync(List<int>? studyIds)
        {
            var q = _context.VisitPlans.AsNoTracking().AsQueryable();
            if (studyIds != null)
            {
                if (studyIds.Count == 0) return Enumerable.Empty<VisitPlan>();
                q = q.Where(v => studyIds.Contains(v.StudyID));
            }
            return await q.OrderBy(v => v.StudyID).ThenBy(v => v.WindowStartDay).ToListAsync();
        }

        public async Task<IEnumerable<VisitPlan>> GetByStudyIDAsync(int studyId)
            => await _context.VisitPlans
                .AsNoTracking()
                .Where(v => v.StudyID == studyId)
                .OrderBy(v => v.WindowStartDay)
                .ToListAsync();

        public async Task<VisitPlan?> GetByIdAsync(int id)
            => await _context.VisitPlans.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

        public async Task<VisitPlan> CreateAsync(VisitPlan plan)
        {
            _context.VisitPlans.Add(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        public async Task<VisitPlan> UpdateAsync(VisitPlan plan)
        {
            _context.VisitPlans.Update(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.VisitPlans.FindAsync(id);
            if (item == null) return false;
            _context.VisitPlans.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
