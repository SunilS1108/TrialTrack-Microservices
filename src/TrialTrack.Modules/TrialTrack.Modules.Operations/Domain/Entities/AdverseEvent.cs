using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class AdverseEvent : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		public DateTime OnsetDate { get; set; }

		[Required]
		[MaxLength(255)]
		public string EventTerm { get; set; } = string.Empty;

		[Required]
		public AESeverity Severity { get; set; }

		[Required]
		public EventYesNo Serious { get; set; }

		[Required]
		public AECausality Causality { get; set; }

		[Required]
		public AEOutcome Outcome { get; set; }

		public string Narrative { get; set; } = string.Empty;

		[Required]
		public AEStatus Status { get; set; }

		// Navigation property — SAEReport is in same context
		public virtual SAEReport? SAEReport { get; set; }
	}
}
