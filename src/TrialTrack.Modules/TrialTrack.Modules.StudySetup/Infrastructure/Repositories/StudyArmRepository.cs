using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{
    public class StudyArmRepository : IStudyArmRepository
    {
        private readonly StudySetupDbContext _context;

        public StudyArmRepository(StudySetupDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudyArm>> GetAllAsync()
            => await _context.StudyArms.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<StudyArm>> GetAllScopedAsync(List<int>? studyIds)
        {
            var q = _context.StudyArms.AsNoTracking().AsQueryable();
            if (studyIds != null)
            {
                if (studyIds.Count == 0) return Enumerable.Empty<StudyArm>();
                q = q.Where(a => studyIds.Contains(a.StudyID));
            }
            return await q.ToListAsync();
        }

        public async Task<IEnumerable<StudyArm>> GetByStudyIDAsync(int studyId)
            => await _context.StudyArms
                .AsNoTracking()
                .Where(a => a.StudyID == studyId)
                .ToListAsync();

        public async Task<StudyArm?> GetByIdAsync(int id)
            => await _context.StudyArms
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<StudyArm> CreateAsync(StudyArm arm)
        {
            _context.StudyArms.Add(arm);
            await _context.SaveChangesAsync();
            return arm;
        }

        public async Task<StudyArm> UpdateAsync(StudyArm arm)
        {
            _context.StudyArms.Update(arm);
            await _context.SaveChangesAsync();
            return arm;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.StudyArms.FindAsync(id);
            if (item == null) return false;
            _context.StudyArms.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
