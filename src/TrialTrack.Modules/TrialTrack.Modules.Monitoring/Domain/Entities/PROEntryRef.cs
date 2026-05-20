using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Domain.Entities
{
	

	public class PROEntryRef : BaseEntity
	{
		[Required]
		public int ProSchedID { get; set; }

		[Required]
		public DateTime OccurrenceDate { get; set; }

		[MaxLength(500)]
		public string PayloadURI { get; set; } = string.Empty;

		public string ScoreJSON { get; set; } = string.Empty;

		[Required]
		public ProEntryStatus Status { get; set; }

		// Navigation property
		[ForeignKey(nameof(ProSchedID))]
		public virtual PROSchedule PROSchedule { get; set; } = null!;
	}
}
