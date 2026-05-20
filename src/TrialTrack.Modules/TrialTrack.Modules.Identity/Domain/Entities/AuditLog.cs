using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.Modules.Identity.Domain.Entities; // For AuditLog
using TrialTrack.SharedKernel;



namespace TrialTrack.Modules.Identity.Domain.Entities
{
	public class AuditLog : BaseEntity
	{
		[Required]
		[ForeignKey("AppUser")]
		public int UserID { get; set; }  // int to matches team's pattern

		[Required]
		[MaxLength(100)]
		public string Action { get; set; } = string.Empty;

		[Required]
		[MaxLength(255)]
		public string Resource { get; set; } = string.Empty;

		[Required]
		public DateTime Timestamp { get; set; }

		public string Metadata { get; set; } = string.Empty;

		// Navigation
		public virtual AppUser? AppUser { get; set; }
	}
}