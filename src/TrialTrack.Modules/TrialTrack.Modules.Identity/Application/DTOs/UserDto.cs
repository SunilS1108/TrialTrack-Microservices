using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class UserDto
	{
		public int Id { get; set; }              // int
		public string Name { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public UserRole Role { get; set; }
		public UserStatus Status { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}