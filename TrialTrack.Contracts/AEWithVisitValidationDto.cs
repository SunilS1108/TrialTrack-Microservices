using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class AEWithVisitValidationDto
	{
		// ── AdverseEvent own fields ───────────────────
		public int AEID { get; set; }
		public int SubjectID { get; set; }
		public DateTime OnsetDate { get; set; }
		public string EventTerm { get; set; }
			= string.Empty;
		public string Severity { get; set; }
			= string.Empty;
		public string Causality { get; set; }
			= string.Empty;
		public string Outcome { get; set; }
			= string.Empty;
		public string Narrative { get; set; }
			= string.Empty;
		public string Status { get; set; }
			= string.Empty;

		// ── Enriched from Visit module ────────────────
		// First completed visit date for this subject
		public DateTime? FirstVisitDate { get; set; }

		// Total completed visits for this subject
		public int CompletedVisitCount { get; set; }

		// Total upcoming visits for this subject
		public int UpcomingVisitCount { get; set; }

		// ── Validation result ─────────────────────────
		public bool IsOnsetDateValid { get; set; }
		public string ValidationMessage { get; set; }
			= string.Empty;
	}
}
