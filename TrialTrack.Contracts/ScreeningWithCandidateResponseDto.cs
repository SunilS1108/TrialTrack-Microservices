using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class ScreeningWithCandidateResponseDto
	{
		// ── From Screening entity (own module) ──────────────────
		public int ScreeningID { get; set; }
		public int StudyID { get; set; }
		public int SiteID { get; set; }
		public DateTime VisitDate { get; set; }
		public int AssessorUserID { get; set; }
		public string ScreeningStatus { get; set; } = string.Empty;  // Ongoing/Eligible/ScreenFail

		// ── From CandidatePublicDto (Recruitment module via HTTP) ─
		public int CandidateID { get; set; }
		public string CandidateName { get; set; } = string.Empty;
		public DateTime CandidateDOB { get; set; }
		public string CandidateGender { get; set; } = string.Empty;
		public string CandidateContactInfo { get; set; } = string.Empty;
		public string ReferralSource { get; set; } = string.Empty;
		public bool ConsentToContact { get; set; }
		public string CandidateStatus { get; set; } = string.Empty;   // New/PreScreen/Screening/Enrolled/ScreenFail/Withdrawn
	}
}
