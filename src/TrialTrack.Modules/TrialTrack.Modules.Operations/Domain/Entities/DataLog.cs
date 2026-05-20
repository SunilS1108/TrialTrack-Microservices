using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class DataLog : BaseEntity
	{
		[Required]
		public int VisitID { get; set; }

		[Required]
		[MaxLength(100)]
		public string FormName { get; set; } = string.Empty;

		public string FieldsJSON { get; set; } = string.Empty;

		/// <summary>Cross-context FK to Identity.User. Stored as string for display; int FK if strict join needed.</summary>
		[MaxLength(150)]
		public string EnteredBy { get; set; } = string.Empty;

		[Required]
		public DateTime EnteredDate { get; set; }

		[Required]
		public LogSource Source { get; set; }

		[Required]
		public LogStatus Status { get; set; }

		// Navigation property
		[ForeignKey(nameof(VisitID))]
		public virtual Visit Visit { get; set; } = null!;
	}
}
