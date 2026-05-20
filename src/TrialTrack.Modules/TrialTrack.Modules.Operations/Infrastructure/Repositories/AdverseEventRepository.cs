using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
    public class AdverseEventRepository : IAdverseEventRepository
    {
        private readonly OperationsDbContext _db;

        public AdverseEventRepository(OperationsDbContext db)
        {
            _db = db;
        }

        public async Task<AdverseEvent> AddAsync(AdverseEvent entity)
        {
            _db.AdverseEvents.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var ent = await _db.AdverseEvents.FindAsync(id);
            if (ent == null) return;
            _db.AdverseEvents.Remove(ent);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<AdverseEvent>> GetAllAsync()
        {
            return await _db.AdverseEvents.AsNoTracking().ToListAsync();
        }

		public async Task<IEnumerable<AdverseEvent>>GetByIdsAsync(List<int> aeIds)
		{
			return await _db.AdverseEvents
				.AsNoTracking()
				.Where(a => aeIds.Contains(a.Id))
				.ToListAsync();
		}

		public async Task<AdverseEvent?> GetByIdAsync(int id)
        {
            return await _db.AdverseEvents.FindAsync(id);
        }

        public async Task<IEnumerable<AdverseEvent>> GetBySubjectAsync(int subjectId)
        {
            return await _db.AdverseEvents.AsNoTracking().Where(a => a.SubjectID == subjectId).ToListAsync();
        }

        public async Task UpdateAsync(AdverseEvent entity)
        {
            _db.AdverseEvents.Update(entity);
            await _db.SaveChangesAsync();
        }
    }
}
