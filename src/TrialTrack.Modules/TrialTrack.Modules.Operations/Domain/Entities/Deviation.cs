using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class Deviation : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		public int VisitID { get; set; }

		[Required]
		public DeviationType Type { get; set; }

		[Required]
		public string Description { get; set; } = string.Empty;

		[Required]
		public DeviationImpact Impact { get; set; }

		[Required]
		public DateTime Date { get; set; }

		[MaxLength(150)]
		public string ReportedBy { get; set; } = string.Empty;

		[Required]
		public DeviationStatus Status { get; set; }

		// Navigation property — VisitID is within Operations boundary
		[ForeignKey(nameof(VisitID))]
		public virtual Visit Visit { get; set; } = null!;
	}
}
