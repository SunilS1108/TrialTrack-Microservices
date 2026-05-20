using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	

	public class RandomizationRef : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		public int SubjectID { get; set; }

		[Required]
		public int ArmID { get; set; }

		[Required]
		public RandomizationMethod Method { get; set; }

		[MaxLength(100)]
		public string SequenceRef { get; set; } = string.Empty;

		[Required]
		public DateTime AllocatedDate { get; set; }

		[MaxLength(150)]
		public string PerformedBy { get; set; } = string.Empty;

		[MaxLength(500)]
		public string EvidenceURI { get; set; } = string.Empty;

		// Navigation properties
		[ForeignKey(nameof(SubjectID))]
		public virtual Subject Subject { get; set; } = null!;

		[ForeignKey(nameof(ArmID))]
		public virtual StudyArm StudyArm { get; set; } = null!;
	}
}
