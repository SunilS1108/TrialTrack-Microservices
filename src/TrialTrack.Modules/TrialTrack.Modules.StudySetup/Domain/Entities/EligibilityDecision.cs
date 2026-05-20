using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	
	public class EligibilityDecision : BaseEntity
	{
		[Required]
		public int ScreeningID { get; set; }

		/// <summary>Cross-context FK to Identity.User (Investigator).</summary>
		[Required]
		public int InvestigatorID { get; set; }

		[Required]
		public EligibilityStatus Decision { get; set; }

		public string Reason { get; set; } = string.Empty;

		[Required]
		public DateTime DecidedDate { get; set; }

		[MaxLength(255)]
		public string SignatureRef { get; set; } = string.Empty;

		// Navigation property — one-to-one with Screening
		[ForeignKey(nameof(ScreeningID))]
		public virtual Screening Screening { get; set; } = null!;
	}
}
