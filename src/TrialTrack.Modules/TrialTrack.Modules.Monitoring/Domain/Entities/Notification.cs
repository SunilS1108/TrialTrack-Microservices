using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Domain.Entities
{
	

	public class Notification : BaseEntity
	{
		[Required]
		public int UserID { get; set; }

		/// <summary>Cross-context FK to StudySetup.Subject. Nullable — some alerts may not be subject-specific.</summary>
		public int? SubjectID { get; set; }

		[Required]
		public string Message { get; set; } = string.Empty;

		[Required]
		public NotificationCategory Category { get; set; }

		[Required]
		public NotificationStatus Status { get; set; }

		[Required]
		public DateTime CreatedDate { get; set; }
	}
} 