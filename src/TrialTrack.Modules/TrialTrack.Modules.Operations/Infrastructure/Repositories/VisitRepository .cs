using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
    public class VisitRepository : IVisitRepository
    {
        private readonly OperationsDbContext _context;

        public VisitRepository(OperationsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Visit>> GetAllAsync()
            => await _context.Visits
                .AsNoTracking()
                .Include(v => v.VisitPlan)
                .OrderBy(v => v.ScheduledDate)
                .ToListAsync();

        public async Task<IEnumerable<Visit>> GetBySubjectIdsAsync(List<int> subjectIds)
        {
            if (subjectIds.Count == 0) return Enumerable.Empty<Visit>();
            return await _context.Visits
                .AsNoTracking()
                .Include(v => v.VisitPlan)
                .Where(v => subjectIds.Contains(v.SubjectID))
                .OrderBy(v => v.ScheduledDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Visit>> GetBySubjectIDAsync(int subjectId)
            => await _context.Visits
                .AsNoTracking()
                .Include(v => v.VisitPlan)
                .Where(v => v.SubjectID == subjectId)
                .OrderBy(v => v.ScheduledDate)
                .ToListAsync();

        //dynamic filter, no unnecessary joins
        public async Task<IEnumerable<Visit>> GetFilteredAsync(VisitFilterDto filter)
        {
            var query = _context.Visits.AsNoTracking().Include(v => v.VisitPlan).AsQueryable();

            if (filter.SubjectID.HasValue)
                query = query.Where(v => v.SubjectID == filter.SubjectID.Value);

            if (!string.IsNullOrEmpty(filter.Status) &&
                Enum.TryParse<VisitStatus>(filter.Status, out var status))
                query = query.Where(v => v.Status == status);

            if (filter.FromDate.HasValue)
                query = query.Where(v => v.ScheduledDate >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(v => v.ScheduledDate <= filter.ToDate.Value);

            return await query.OrderBy(v => v.ScheduledDate).ToListAsync();
        }

        public async Task<Visit?> GetByIdAsync(int id)
            => await _context.Visits.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

        public async Task<Visit?> GetByIdWithDetailsAsync(int id)
            => await _context.Visits
                .AsNoTracking()
                .Include(v => v.VisitPlan)
                .Include(v => v.DataLogs)
                .Include(v => v.LabResults)
                .Include(v => v.Deviations)
                .Include(v => v.DataQueries)
                .FirstOrDefaultAsync(v => v.Id == id);

        public async Task<Visit> CreateAsync(Visit visit)
        {
            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();
            return visit;
        }

        public async Task<Visit> UpdateAsync(Visit visit)
        {
            _context.Visits.Update(visit);
            await _context.SaveChangesAsync();
            return visit;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Visits.FindAsync(id);
            if (item == null) return false;
            _context.Visits.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
