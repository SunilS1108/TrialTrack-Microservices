using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{

    public class SiteRepository : ISiteRepository
    {
        private readonly StudySetupDbContext _context;

        public SiteRepository(StudySetupDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Site>> GetAllAsync()
            => await _context.Sites
                .AsNoTracking()
                .OrderBy(s => s.SiteCode)
                .ToListAsync();

        public async Task<IEnumerable<Site>> GetAllScopedAsync(List<int>? studyIds, List<int>? siteIds)
        {
            var q = _context.Sites.AsNoTracking().AsQueryable();
            if (studyIds != null)
            {
                if (studyIds.Count == 0) return Enumerable.Empty<Site>();
                q = q.Where(s => studyIds.Contains(s.StudyID));
            }
            if (siteIds != null)
            {
                if (siteIds.Count == 0) return Enumerable.Empty<Site>();
                q = q.Where(s => siteIds.Contains(s.Id));
            }
            return await q.OrderBy(s => s.SiteCode).ToListAsync();
        }

        public async Task<IEnumerable<Site>> GetByStudyIDAsync(int studyId)
            => await _context.Sites
                .AsNoTracking()
                .Where(s => s.StudyID == studyId)
                .OrderBy(s => s.SiteCode)
                .ToListAsync();

        public async Task<Site?> GetByIdAsync(int id)
            => await _context.Sites
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<Site?> GetBySiteCodeAsync(string siteCode)
            => await _context.Sites
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SiteCode == siteCode);

        public async Task<Site> CreateAsync(Site site)
        {
            _context.Sites.Add(site);
            await _context.SaveChangesAsync();
            return site;
        }

        public async Task<Site> UpdateAsync(Site site)
        {
            _context.Sites.Update(site);
            await _context.SaveChangesAsync();
            return site;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Sites.FindAsync(id);
            if (item == null) return false;
            _context.Sites.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
