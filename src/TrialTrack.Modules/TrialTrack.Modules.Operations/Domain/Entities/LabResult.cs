using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class LabResult : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		public int VisitID { get; set; }

		[Required]
		[MaxLength(100)]
		public string Analyte { get; set; } = string.Empty;

		[Required]
		public double Value { get; set; }

		[MaxLength(50)]
		public string Unit { get; set; } = string.Empty;

		public string RefRangeJSON { get; set; } = string.Empty;

		[Required]
		public LabFlag Flag { get; set; }

		[Required]
		public DateTime CollectedDate { get; set; }

		public DateTime? ReportedDate { get; set; }

		[MaxLength(500)]
		public string SourceURI { get; set; } = string.Empty;

		// Navigation property — VisitID is within Operations boundary
		[ForeignKey(nameof(VisitID))]
		public virtual Visit Visit { get; set; } = null!;
	}
}
