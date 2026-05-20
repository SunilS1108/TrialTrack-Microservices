using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	public class ConsentVersion : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		[MaxLength(20)]
		public string VersionNo { get; set; } = string.Empty;

		[Required]
		public DateTime EffectiveFrom { get; set; }

		[Required]
		public DateTime EffectiveTo { get; set; }

		[MaxLength(50)]
		public string Language { get; set; } = string.Empty;

		[Required]
		[MaxLength(50)]
		public string Status { get; set; } = string.Empty;

		// Navigation properties
		[ForeignKey(nameof(StudyID))]
		public virtual Study Study { get; set; } = null!;

		public virtual ICollection<ConsentRecord> ConsentRecords { get; set; } = new List<ConsentRecord>();
	}
}
