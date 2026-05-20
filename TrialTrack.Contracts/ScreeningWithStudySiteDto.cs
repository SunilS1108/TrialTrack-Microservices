using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts.Studies;

namespace TrialTrack.Contracts
{
	public class ScreeningWithStudySiteDto
	{
		// ── Screening own fields ──────────────────────
		public int ScreeningID { get; set; }
		public int CandidateID { get; set; }
		public int StudyID { get; set; }
		public int SiteID { get; set; }
		public DateTime VisitDate { get; set; }
		public int AssessorUserID { get; set; }
		public string Status { get; set; }
			= string.Empty;

		// ── Enriched from Study ───────────────────────
		public string ProtocolNo { get; set; }
			= string.Empty;
		public string StudyTitle { get; set; }
			= string.Empty;
		public string StudyPhase { get; set; }
			= string.Empty;
		public string StudyIndication { get; set; }
			= string.Empty;
		public string StudyStatus { get; set; }
			= string.Empty;

		// ── Enriched from Site ────────────────────────
		public string SiteCode { get; set; }
			= string.Empty;
		public string SiteName { get; set; }
			= string.Empty;
		public string SiteStatus { get; set; }
			= string.Empty;

		public List<EligibilityRulePublicDto> EligibilityRules { get; set; } = new();
	}
}
