using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{
	public class RandomizationRefRepository : IRandomizationRefRepository
	{
		private readonly StudySetupDbContext _context;

		public RandomizationRefRepository(StudySetupDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<RandomizationRef>> GetByStudy(int studyId)
			=> await _context.RandomizationRefs
				.AsNoTracking()
				.Where(r => r.StudyID == studyId)
				.OrderBy(r => r.AllocatedDate)
				.ToListAsync();

		public async Task<RandomizationRef?> GetById(int randId)
			=> await _context.RandomizationRefs
				.AsNoTracking()
				.FirstOrDefaultAsync(r => r.Id == randId);

		public async Task<RandomizationRef> Add(RandomizationRef rand)
		{
			_context.RandomizationRefs.Add(rand);
			await _context.SaveChangesAsync();
			return rand;
		}

		public async Task Update(RandomizationRef rand)
		{
			_context.RandomizationRefs.Update(rand);
			await _context.SaveChangesAsync();
		}

		public async Task<bool> Delete(int randId)
		{
			var rand = await _context.RandomizationRefs.FindAsync(randId);
			if (rand == null) return false;
			_context.RandomizationRefs.Remove(rand);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
