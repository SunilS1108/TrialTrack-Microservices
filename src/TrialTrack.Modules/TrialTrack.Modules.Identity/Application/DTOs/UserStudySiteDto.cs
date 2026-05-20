using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class UserStudySiteDto
	{
		public int Id { get; set; }
		public int UserID { get; set; }
		public string UserName { get; set; } = string.Empty;
		public string UserEmail { get; set; } = string.Empty;
		public int StudyID { get; set; }
		public int SiteID { get; set; }
		public UserRole RoleInStudy { get; set; }
		public DateTime AssignedDate { get; set; }
		public UserStudySiteStatus Status { get; set; }
	}
}