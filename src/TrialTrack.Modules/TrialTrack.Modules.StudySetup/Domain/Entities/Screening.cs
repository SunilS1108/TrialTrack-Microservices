using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	
	public class Screening : BaseEntity
	{
		[Required]
		public int CandidateID { get; set; }

		[Required]
		public int StudyID { get; set; }

		[Required]
		public int SiteID { get; set; }

		[Required]
		public DateTime VisitDate { get; set; }

		/// <summary>Cross-context FK to Identity.User (Assessor).</summary>
		[Required]
		public int AssessorUserID { get; set; }

		[Required]
		public ScreeningStatus Status { get; set; }

		// Navigation properties (within StudySetup boundary)
		[ForeignKey(nameof(StudyID))]
		public virtual Study Study { get; set; } = null!;

		[ForeignKey(nameof(SiteID))]
		public virtual Site Site { get; set; } = null!;

		public virtual ICollection<CriterionCheck> CriterionChecks { get; set; } = new List<CriterionCheck>();
		public virtual EligibilityDecision? EligibilityDecision { get; set; }
	}
}
