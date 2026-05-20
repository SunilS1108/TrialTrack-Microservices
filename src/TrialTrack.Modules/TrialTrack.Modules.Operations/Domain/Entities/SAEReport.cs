using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class SAEReport : BaseEntity
	{
		[Required]
		public int AEID { get; set; }

		[Required]
		public DateTime ReportedDate { get; set; }

		/// <summary>Cross-context FK to Identity.User (Reporter).</summary>
		[Required]
		public int ReporterUserID { get; set; }

		[Required]
		public string RegulatoryRef { get; set; } = string.Empty;

		[Required]
		public string ActionsTaken { get; set; } = string.Empty;

		[Required]
		public SAEStatus Status { get; set; }

		// Navigation property
		[ForeignKey(nameof(AEID))]
		public virtual AdverseEvent AdverseEvent { get; set; } = null!;
	}
}
