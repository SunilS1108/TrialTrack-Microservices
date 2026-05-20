using System.ComponentModel.DataAnnotations;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class AssignUserDto
	{
		[Required]
		public int UserID { get; set; }

		[Required]
		public int StudyID { get; set; }

		[Required]
		public int SiteID { get; set; }

		[Required]
		public UserRole RoleInStudy { get; set; }
	}
}