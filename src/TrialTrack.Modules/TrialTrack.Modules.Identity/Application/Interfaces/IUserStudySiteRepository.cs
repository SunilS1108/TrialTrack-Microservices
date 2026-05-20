using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Application.Interfaces
{
	public interface IUserStudySiteRepository
	{
		// Get all assignments for a user
		Task<IEnumerable<UserStudySite>> GetByUserIdAsync(int userId);

		// Get all users assigned to a study
		Task<IEnumerable<UserStudySite>> GetByStudyIdAsync(int studyId);

		// Get all users assigned to a site
		Task<IEnumerable<UserStudySite>> GetBySiteIdAsync(int siteId);

		// Get specific assignment
		Task<UserStudySite?> GetByUserStudySiteAsync(
			int userId, int studyId, int siteId);

		// Assign user to study+site
		Task<UserStudySite> CreateAsync(UserStudySite assignment);

		// Remove assignment
		Task<bool> DeleteAsync(int id);

		// Check if user has access to study+site
		Task<bool> HasAccessAsync(int userId, int studyId, int siteId);
	}
}