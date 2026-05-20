using TrialTrack.Modules.Identity.Application.DTOs;
using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Application.Mappings
{
	public static class IdentityMapper
	{
		//  AppUser to UserDto 
		public static UserDto ToDto(AppUser user)
		{
			return new UserDto
			{
				Id = user.Id,
				Name = user.Name,
				Email = user.Email ?? string.Empty,
				Phone = user.PhoneNumber ?? string.Empty,
				Role = user.Role,
				Status = user.Status,
				CreatedAt = user.CreatedAt
			};
		}

		//  List<AppUser> to List<UserDto> 
		public static IEnumerable<UserDto> ToDtoList(IEnumerable<AppUser> users)
		{
			return users.Select(ToDto);
		}

		//  RegisterDto to AppUser 
		public static AppUser ToEntity(RegisterDto dto)
		{
			return new AppUser
			{
				Name = dto.Name,
				UserName = dto.Email,
				Email = dto.Email,
				PhoneNumber = dto.Phone,
				Role = dto.Role,
				//Status = AppUser.ActiveStatus,
				CreatedAt = DateTime.UtcNow
			};
		}

		//  AuditLog to AuditLogDto 
		public static AuditLogDto ToDto(AuditLog log)
		{
			return new AuditLogDto
			{
				Id = log.Id,
				UserID = log.UserID,
				UserName = log.AppUser?.Name ?? string.Empty,
				Action = log.Action,
				Resource = log.Resource,
				Timestamp = log.Timestamp,
				Metadata = log.Metadata
			};
		}

		//  List<AuditLog> to List<AuditLogDto> 
		public static IEnumerable<AuditLogDto> ToDtoList(IEnumerable<AuditLog> logs)
		{
			return logs.Select(ToDto);
		}
	}
}