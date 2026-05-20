using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{
    public class StudyRepository : IStudyRepository
    {
        private readonly StudySetupDbContext _context;

        public StudyRepository(StudySetupDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Study>> GetAllAsync()
            => await _context.Studies
                .AsNoTracking()
                .OrderBy(s => s.ProtocolNo)
                .ToListAsync();

        public async Task<IEnumerable<Study>> GetAllScopedAsync(List<int>? studyIds)
        {
            var q = _context.Studies.AsNoTracking().AsQueryable();
            if (studyIds != null)
            {
                if (studyIds.Count == 0) return Enumerable.Empty<Study>();
                q = q.Where(s => studyIds.Contains(s.Id));
            }
            return await q.OrderBy(s => s.ProtocolNo).ToListAsync();
        }

        public async Task<Study?> GetByIdAsync(int id)
            => await _context.Studies
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

        // US10 — full config
        public async Task<Study?> GetByIdWithDetailsAsync(int id)
            => await _context.Studies
                .AsNoTracking()
                .Include(s => s.StudyArms)
                .Include(s => s.Sites)
                .Include(s => s.EligibilityRules)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<Study?> GetByProtocolNoAsync(string protocolNo)
            => await _context.Studies
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.ProtocolNo == protocolNo);

        public async Task<bool> ProtocolNoExistsAsync(string protocolNo)
            => await _context.Studies
                .AnyAsync(s => s.ProtocolNo == protocolNo);

        public async Task<Study> CreateAsync(Study study)
        {
            _context.Studies.Add(study);
            await _context.SaveChangesAsync();
            return study;
        }

        public async Task<Study> UpdateAsync(Study study)
        {
            _context.Studies.Update(study);
            await _context.SaveChangesAsync();
            return study;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Studies.FindAsync(id);
            if (item == null) return false;
            _context.Studies.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
