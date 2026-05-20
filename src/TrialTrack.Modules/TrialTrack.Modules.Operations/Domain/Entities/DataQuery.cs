using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class DataQuery : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		public int VisitID { get; set; }

		[MaxLength(100)]
		public string FieldRef { get; set; } = string.Empty;

		[Required]
		public string Question { get; set; } = string.Empty;

		[MaxLength(150)]
		public string RaisedBy { get; set; } = string.Empty;

		[Required]
		public DateTime RaisedDate { get; set; }

		public string Response { get; set; } = string.Empty;

		[MaxLength(150)]
		public string RespondedBy { get; set; } = string.Empty;

		public DateTime? RespondedDate { get; set; }

		[Required]
		public QueryStatus Status { get; set; }

		// Navigation property — VisitID is within Operations boundary
		[ForeignKey(nameof(VisitID))]
		public virtual Visit Visit { get; set; } = null!;
	}
}
