using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class VisitPlan : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		[MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		[Required]
		public int WindowStartDay { get; set; }

		[Required]
		public int WindowEndDay { get; set; }

		[Required]
		public YesNo RequiredFlag { get; set; }

		// Navigation property
		public virtual ICollection<Visit> Visits { get; set; } = new List<Visit>();
	}
}
