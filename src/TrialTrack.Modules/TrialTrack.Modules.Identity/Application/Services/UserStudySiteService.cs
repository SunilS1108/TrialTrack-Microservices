using TrialTrack.Modules.Identity.Application.DTOs;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Application.Services
{
	public class UserStudySiteService : IUserStudySiteService
	{
		private readonly IUserStudySiteRepository _repo;
		private readonly IAuditLogRepository _auditLog;

		public UserStudySiteService(
			IUserStudySiteRepository repo,
			IAuditLogRepository auditLog)
		{
			_repo = repo;
			_auditLog = auditLog;
		}

		public async Task<UserStudySiteDto?> AssignUserAsync(AssignUserDto dto)
		{
			// Check if already assigned
			var existing = await _repo.GetByUserStudySiteAsync(
				dto.UserID, dto.StudyID, dto.SiteID);

			if (existing != null) return null; // already assigned

			var assignment = new UserStudySite
			{
				UserID = dto.UserID,
				StudyID = dto.StudyID,
				SiteID = dto.SiteID,
				RoleInStudy = dto.RoleInStudy,
				AssignedDate = DateTime.UtcNow
			};

			var result = await _repo.CreateAsync(assignment);

			await _auditLog.CreateAsync(new AuditLog
			{
				UserID = dto.UserID,
				Action = "ASSIGN_STUDY_SITE",
				Resource = $"Study:{dto.StudyID}/Site:{dto.SiteID}",
				Metadata = $"Role: {dto.RoleInStudy}"
			});

			return ToDto(result);
		}

		public async Task<bool> RemoveUserAsync(int assignmentId)
		{
			return await _repo.DeleteAsync(assignmentId);
		}

		public async Task<IEnumerable<UserStudySiteDto>>
			GetUserAssignmentsAsync(int userId)
		{
			var assignments = await _repo.GetByUserIdAsync(userId);
			return assignments.Select(ToDto);
		}

		public async Task<IEnumerable<UserStudySiteDto>>
			GetStudyUsersAsync(int studyId)
		{
			var assignments = await _repo.GetByStudyIdAsync(studyId);
			return assignments.Select(ToDto);
		}

		public async Task<IEnumerable<UserStudySiteDto>>
			GetSiteUsersAsync(int siteId)
		{
			var assignments = await _repo.GetBySiteIdAsync(siteId);
			return assignments.Select(ToDto);
		}

		public async Task<bool> HasAccessAsync(
			int userId, int studyId, int siteId)
		{
			return await _repo.HasAccessAsync(userId, studyId, siteId);
		}

		// Manual mapping
		private static UserStudySiteDto ToDto(UserStudySite u)
		{
			return new UserStudySiteDto
			{
				Id = u.Id,
				UserID = u.UserID,
				UserName = u.AppUser?.Name ?? string.Empty,
				UserEmail = u.AppUser?.Email ?? string.Empty,
				StudyID = u.StudyID,
				SiteID = u.SiteID,
				RoleInStudy = u.RoleInStudy,
				AssignedDate = u.AssignedDate,
				Status = u.Status
			};
		}
	}
}