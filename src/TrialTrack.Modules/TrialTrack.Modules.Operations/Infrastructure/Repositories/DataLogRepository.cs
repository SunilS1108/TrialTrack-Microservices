using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
    public class DataLogRepository : IDataLogRepository
    {
        private readonly OperationsDbContext _context;

        public DataLogRepository(OperationsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DataLog>> GetAllAsync()
            => await _context.DataLogs.AsNoTracking().OrderByDescending(d => d.EnteredDate).ToListAsync();

        // Joins with Visits in same DbContext to filter by accessible SubjectIDs
        public async Task<IEnumerable<DataLog>> GetByScopedSubjectIdsAsync(List<int> subjectIds)
        {
            if (subjectIds.Count == 0) return Enumerable.Empty<DataLog>();

            var accessibleVisitIds = await _context.Visits
                .AsNoTracking()
                .Where(v => subjectIds.Contains(v.SubjectID))
                .Select(v => v.Id)
                .ToListAsync();

            if (accessibleVisitIds.Count == 0) return Enumerable.Empty<DataLog>();

            return await _context.DataLogs
                .AsNoTracking()
                .Where(d => accessibleVisitIds.Contains(d.VisitID))
                .OrderByDescending(d => d.EnteredDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<DataLog>> GetByVisitIDAsync(int visitId)
            => await _context.DataLogs
                .AsNoTracking()
                .Where(d => d.VisitID == visitId)
                .OrderBy(d => d.EnteredDate)
                .ToListAsync();

        // dynamic filter
        public async Task<IEnumerable<DataLog>> GetFilteredAsync(DataLogFilterDto filter)
        {
            var query = _context.DataLogs.AsNoTracking().AsQueryable();

            if (filter.VisitID.HasValue)
                query = query.Where(d => d.VisitID == filter.VisitID.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(d => d.EnteredDate >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(d => d.EnteredDate <= filter.ToDate.Value);

            if (!string.IsNullOrEmpty(filter.Status) &&
                Enum.TryParse<LogStatus>(filter.Status, out var status))
                query = query.Where(d => d.Status == status);

            return await query.OrderByDescending(d => d.EnteredDate).ToListAsync();
        }

        public async Task<DataLog?> GetByIdAsync(int id)
            => await _context.DataLogs.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);

        public async Task<DataLog> CreateAsync(DataLog log)
        {
            _context.DataLogs.Add(log);
            await _context.SaveChangesAsync();
            return log;
        }

        public async Task<DataLog> UpdateAsync(DataLog log)
        {
            _context.DataLogs.Update(log);
            await _context.SaveChangesAsync();
            return log;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.DataLogs.FindAsync(id);
            if (item == null) return false;
            _context.DataLogs.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

