using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	
	public class EligibilityRule : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		public RuleType RuleType { get; set; }

		[Required]
		public string ExpressionJSON { get; set; } = string.Empty;

		[Required]
		public RuleSeverity Severity { get; set; }

		[Required]
		[MaxLength(50)]
		public string Status { get; set; } = string.Empty;

		// Navigation properties
		[ForeignKey(nameof(StudyID))]
		public virtual Study Study { get; set; } = null!;

		public virtual ICollection<CriterionCheck> CriterionChecks { get; set; } = new List<CriterionCheck>();
	}
}
