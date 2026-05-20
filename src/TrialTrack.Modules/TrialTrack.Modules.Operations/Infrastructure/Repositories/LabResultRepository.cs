using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
    public class LabResultRepository : ILabResultRepository
    {
        private readonly OperationsDbContext _db;

        public LabResultRepository(OperationsDbContext db)
        {
            _db = db;
        }

        public async Task<LabResult> AddAsync(LabResult entity)
        {
            _db.LabResults.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var ent = await _db.LabResults.FindAsync(id);
            if (ent == null) return;
            _db.LabResults.Remove(ent);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<LabResult>> GetAllAsync()
        {
            return await _db.LabResults.AsNoTracking().ToListAsync();
        }

        public async Task<LabResult?> GetByIdAsync(int id)
        {
            return await _db.LabResults.FindAsync(id);
        }

        public async Task<IEnumerable<LabResult>> GetBySubjectAsync(int subjectId)
        {
            return await _db.LabResults.AsNoTracking().Where(l => l.SubjectID == subjectId).ToListAsync();
        }

		public async Task<IEnumerable<LabResult>> GetBySubjectIdsAsync(List<int> subjectIds)
		{
			return await _db.LabResults
				.AsNoTracking()
				.Where(l => subjectIds.Contains(l.SubjectID))
				.ToListAsync();
		}

		public async Task UpdateAsync(LabResult entity)
        {
            _db.LabResults.Update(entity);
            await _db.SaveChangesAsync();
        }
    }
}
