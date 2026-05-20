using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	

	public class Subject : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		public int SiteID { get; set; }

		/// <summary>Cross-context FK to Recruitment.Candidate.</summary>
		[Required]
		public int CandidateID { get; set; }

		[Required]
		[MaxLength(50)]
		public string SubjectCode { get; set; } = string.Empty;

		[Required]
		public DateTime EnrollmentDate { get; set; }

		[Required]
		public SubjectStatus Status { get; set; }

		// Navigation properties
		[ForeignKey(nameof(StudyID))]
		public virtual Study Study { get; set; } = null!;

		[ForeignKey(nameof(SiteID))]
		public virtual Site Site { get; set; } = null!;

		public virtual RandomizationRef? RandomizationRef { get; set; }
	}
}
