using TrialTrack.Modules.Identity.Application.DTOs;

namespace TrialTrack.Modules.Identity.Application.Interfaces
{
	public interface IUserStudySiteService
	{
		// Assign user to study and site
		Task<UserStudySiteDto?> AssignUserAsync(AssignUserDto dto);

		// Remove user from study and site
		Task<bool> RemoveUserAsync(int assignmentId);

		// Get all studies/sites a user is assigned to
		Task<IEnumerable<UserStudySiteDto>> GetUserAssignmentsAsync(int userId);

		// Get all users for a study
		Task<IEnumerable<UserStudySiteDto>> GetStudyUsersAsync(int studyId);

		// Get all users for a site
		Task<IEnumerable<UserStudySiteDto>> GetSiteUsersAsync(int siteId);

		// Check if user has access to study+site
		Task<bool> HasAccessAsync(int userId, int studyId, int siteId);
	}
}