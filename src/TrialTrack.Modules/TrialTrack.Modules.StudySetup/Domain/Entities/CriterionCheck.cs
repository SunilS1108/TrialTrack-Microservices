using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	
	public class CriterionCheck : BaseEntity
	{
		[Required]
		public int ScreeningID { get; set; }

		[Required]
		public int RuleID { get; set; }

		[Required]
		public CheckResult Result { get; set; }

		public string EvidenceJSON { get; set; } = string.Empty;

		[Required]
		public DateTime CheckedDate { get; set; }

		// Navigation properties
		[ForeignKey(nameof(ScreeningID))]
		public virtual Screening Screening { get; set; } = null!;

		[ForeignKey(nameof(RuleID))]
		public virtual EligibilityRule EligibilityRule { get; set; } = null!;
	}
}
