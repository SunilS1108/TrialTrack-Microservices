using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Infrastructure.Repositories
{
	public class UserStudySiteRepository : IUserStudySiteRepository
	{
		private readonly IdentityDbContext _context;

		public UserStudySiteRepository(IdentityDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<UserStudySite>> GetByUserIdAsync(int userId)
			=> await _context.UserStudySites
				.Include(u => u.AppUser)
				.Where(u => u.UserID == userId)
				.ToListAsync();

		public async Task<IEnumerable<UserStudySite>> GetByStudyIdAsync(int studyId)
			=> await _context.UserStudySites
				.Include(u => u.AppUser)
				.Where(u => u.StudyID == studyId)
				.ToListAsync();

		public async Task<IEnumerable<UserStudySite>> GetBySiteIdAsync(int siteId)
			=> await _context.UserStudySites
				.Include(u => u.AppUser)
				.Where(u => u.SiteID == siteId)
				.ToListAsync();

		public async Task<UserStudySite?> GetByUserStudySiteAsync(
			int userId, int studyId, int siteId)
			=> await _context.UserStudySites
				.Include(u => u.AppUser)
				.FirstOrDefaultAsync(u =>
					u.UserID == userId &&
					u.StudyID == studyId &&
					u.SiteID == siteId);

		public async Task<UserStudySite> CreateAsync(UserStudySite assignment)
		{
			_context.UserStudySites.Add(assignment);
			await _context.SaveChangesAsync();
			return assignment;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var assignment = await _context.UserStudySites
				.FirstOrDefaultAsync(u => u.Id == id);
			if (assignment == null) return false;

			_context.UserStudySites.Remove(assignment);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> HasAccessAsync(
			int userId, int studyId, int siteId)
			=> await _context.UserStudySites
				.AnyAsync(u =>
					u.UserID == userId &&
					u.StudyID == studyId &&
					u.SiteID == siteId &&
					u.Status == SharedKernel.Enums.Enum
						.UserStudySiteStatus.Active);
	}
}