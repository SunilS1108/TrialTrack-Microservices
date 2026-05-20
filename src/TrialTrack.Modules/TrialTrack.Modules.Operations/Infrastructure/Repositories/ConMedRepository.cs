using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure;

namespace TrialTrack.Modules.Operations.Infrastructure.Repositories
{
    public class ConMedRepository : IConMedRepository
    {
        private readonly OperationsDbContext _db;

        public ConMedRepository(OperationsDbContext db)
        {
            _db = db;
        }

        public async Task<ConMed> AddAsync(ConMed entity)
        {
            _db.ConMeds.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var ent = await _db.ConMeds.FindAsync(id);
            if (ent == null) return;
            _db.ConMeds.Remove(ent);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<ConMed>> GetAllAsync()
        {
            return await _db.ConMeds.AsNoTracking().ToListAsync();
        }

        public async Task<ConMed?> GetByIdAsync(int id)
        {
            return await _db.ConMeds.FindAsync(id);
        }

        public async Task<IEnumerable<ConMed>> GetBySubjectAsync(int subjectId)
        {
            return await _db.ConMeds.AsNoTracking().Where(c => c.SubjectID == subjectId).ToListAsync();
        }

        public async Task UpdateAsync(ConMed entity)
        {
            _db.ConMeds.Update(entity);
            await _db.SaveChangesAsync();
        }
    }
}
