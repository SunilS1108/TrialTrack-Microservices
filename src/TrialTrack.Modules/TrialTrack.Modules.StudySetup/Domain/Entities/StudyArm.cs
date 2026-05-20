using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	public class StudyArm : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		[MaxLength(100)]
		public string ArmName { get; set; } = string.Empty;

		[MaxLength(50)]
		public string AllocationRatio { get; set; } = string.Empty;

		[Required]
		[MaxLength(50)]
		public string Status { get; set; } = string.Empty;

		// Navigation properties
		[ForeignKey(nameof(StudyID))]
		public virtual Study Study { get; set; } = null!;

		public virtual ICollection<RandomizationRef> RandomizationRefs { get; set; } = new List<RandomizationRef>();

	}
}

