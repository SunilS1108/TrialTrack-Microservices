using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{
	public class ConsentVersionRepository : IConsentVersionRepository
	{
		private readonly StudySetupDbContext _context;

		public ConsentVersionRepository(StudySetupDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<ConsentVersion>> GetConsentVersions(int studyId)
			=> await _context.ConsentVersions
				.AsNoTracking()
				.Where(v => v.StudyID == studyId)
				.OrderBy(v => v.VersionNo)
				.ToListAsync();

		public async Task<ConsentVersion?> GetById(int versionId)
			=> await _context.ConsentVersions
				.AsNoTracking()
				.FirstOrDefaultAsync(v => v.Id == versionId);

		public async Task<bool> VersionNoExistsAsync(int studyId, string versionNo)
			=> await _context.ConsentVersions
				.AnyAsync(v => v.StudyID == studyId && v.VersionNo == versionNo);

		public async Task<ConsentVersion> AddConsentVersion(ConsentVersion version)
		{
			_context.ConsentVersions.Add(version);
			await _context.SaveChangesAsync();
			return version;
		}

		public async Task<ConsentVersion> UpdateConsentVersion(ConsentVersion version)
		{
			_context.ConsentVersions.Update(version);
			await _context.SaveChangesAsync();
			return version;
		}

		public async Task<bool> RetireConsentVersion(int versionId)
		{
			var version = await _context.ConsentVersions.FindAsync(versionId);
			if (version == null) return false;
			version.Status = "Retired";
			_context.ConsentVersions.Update(version);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}