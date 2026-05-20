using Microsoft.AspNetCore.Identity;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Domain.Entities
{
	public class AppUser : IdentityUser<int>
	{
		
		public string Name { get; set; } = string.Empty;
		public UserRole Role { get; set; }
		public UserStatus Status { get; set; } = UserStatus.Active;
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public DateTime? UpdatedAt { get; set; }

		// Refresh token fields
		public string? RefreshToken { get; set; }
		public DateTime? RefreshTokenExpiry { get; set; }

		// Navigation
		public virtual ICollection<AuditLog>? AuditLogs { get; set; }

		//  Constant for default status
		//public static UserStatus ActiveStatus => UserStatus.Active;
		public virtual ICollection<UserStudySite>? UserStudySites { get; set; }


		// NEW — tracks last API activity for inactivity timeout
		public DateTime? LastActiveAt { get; set; }
	}
}