using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	public class Study : BaseEntity
	{
		[Required]
		[MaxLength(50)]
		public string ProtocolNo { get; set; } = string.Empty;

		[Required]
		[MaxLength(255)]
		public string Title { get; set; } = string.Empty;

		[Required]
		public StudyPhase Phase { get; set; }

		[MaxLength(150)]
		public string Indication { get; set; } = string.Empty;

		[Required]
		public DateTime StartDate { get; set; }

		[Required]
		public DateTime EndDate { get; set; }

		[Required]
		[MaxLength(50)]
		public string Status { get; set; } = string.Empty;

		// Navigation properties (within StudySetup boundary)
		public virtual ICollection<StudyArm> StudyArms { get; set; } = new List<StudyArm>();
		public virtual ICollection<Site> Sites { get; set; } = new List<Site>();
		public virtual ICollection<EligibilityRule> EligibilityRules { get; set; } = new List<EligibilityRule>();
		public virtual ICollection<ConsentVersion> ConsentVersions { get; set; } = new List<ConsentVersion>();
		public virtual ICollection<ConsentRecord> ConsentRecords { get; set; } = new List<ConsentRecord>();
		public virtual ICollection<Screening> Screenings { get; set; } = new List<Screening>();
		public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();



	}
	
}
