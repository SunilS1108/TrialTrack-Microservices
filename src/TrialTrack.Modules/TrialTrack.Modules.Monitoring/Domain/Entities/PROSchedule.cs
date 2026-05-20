using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Domain.Entities
{
	

	public class PROSchedule : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		[MaxLength(100)]
		public string Instrument { get; set; } = string.Empty;

		[Required]
		public ProFrequency Frequency { get; set; }

		[Required]
		public DateTime StartDate { get; set; }

		[Required]
		public DateTime EndDate { get; set; }

		[Required]
		public ProScheduleStatus Status { get; set; }

		// Navigation property
		public virtual ICollection<PROEntryRef> PROEntryRefs { get; set; } = new List<PROEntryRef>();
	}
}
