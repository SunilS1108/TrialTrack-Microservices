using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
    public class SAEReportRepository : ISAEReportRepository
    {
        private readonly OperationsDbContext _db;

        public SAEReportRepository(OperationsDbContext db)
        {
            _db = db;
        }

        public async Task<SAEReport> AddAsync(SAEReport entity)
        {
            _db.SAEReports.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var ent = await _db.SAEReports.FindAsync(id);
            if (ent == null) return;
            _db.SAEReports.Remove(ent);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<SAEReport>> GetAllAsync()
        {
            return await _db.SAEReports.AsNoTracking().ToListAsync();
        }

        public async Task<SAEReport?> GetByIdAsync(int id)
        {
            return await _db.SAEReports.FindAsync(id);
        }

        public async Task UpdateAsync(SAEReport entity)
        {
            _db.SAEReports.Update(entity);
            await _db.SaveChangesAsync();
        }
    }
}
