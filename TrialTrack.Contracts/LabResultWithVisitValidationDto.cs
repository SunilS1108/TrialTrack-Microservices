using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class LabResultWithVisitValidationDto
	{
		// ── LabResult own fields ──────────────────────
		public int LabResID { get; set; }
		public int SubjectID { get; set; }
		public int VisitID { get; set; }
		public string Analyte { get; set; }
			= string.Empty;
		public double Value { get; set; }
		public string Units { get; set; }
			= string.Empty;
		public string RefRangeJSON { get; set; }
			= string.Empty;
		public string Flag { get; set; }
			= string.Empty;
		public DateTime CollectedDate { get; set; }
		public DateTime? ReportedDate { get; set; }
		public string SourceURI { get; set; }
			= string.Empty;

		// ── Enriched from Visit module ────────────────
		public DateTime VisitScheduledDate { get; set; }
		public DateTime? VisitActualDate { get; set; }
		public string VisitOutcome { get; set; }
			= string.Empty;
		public string VisitStatus { get; set; }
			= string.Empty;

		// ── Validation result ─────────────────────────
		// true = visit is completed — lab result valid
		// false = visit not completed — lab result invalid
		public bool IsVisitCompleted { get; set; }
		public string ValidationMessage { get; set; }
			= string.Empty;
	}
}
