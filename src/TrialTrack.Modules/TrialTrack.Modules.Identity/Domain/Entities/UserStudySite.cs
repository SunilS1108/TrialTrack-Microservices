using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Domain.Entities
{
	public class UserStudySite : BaseEntity
	{
		//  Same module FK (Identity) 
		// Full FK relationship — AppUser is in same module
		[Required]
		[ForeignKey("AppUser")]
		public int UserID { get; set; }

		//  Cross module references (StudySetup) 
		// StudyID references Study table in StudySetup module
		// No navigation property — cross-module boundary
		[Required]
		public int StudyID { get; set; }

		// SiteID references Site table in StudySetup module
		// No navigation property — cross-module boundary
		[Required]
		public int SiteID { get; set; }

		[Required]
		public UserRole RoleInStudy { get; set; }

		[Required]
		public DateTime AssignedDate { get; set; }
			= DateTime.UtcNow;

		[Required]
		public UserStudySiteStatus Status { get; set; }
			= UserStudySiteStatus.Active;

		// Navigation — only AppUser (same module)
		public virtual AppUser? AppUser { get; set; }
	}
}