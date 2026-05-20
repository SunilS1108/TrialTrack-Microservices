using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class ScreeningListItemDto
	{
		public int ScreeningID { get; set; }
		public int CandidateID { get; set; }
		public int StudyID { get; set; }
		public int SiteID { get; set; }
		public DateTime VisitDate { get; set; }

		public string ScreeningStatus { get; set; }
			= string.Empty;
		// "Ongoing/Eligible/ScreenFail"

		// ── Enriched from Candidate ───────────────────
		public string CandidateName { get; set; }
			= string.Empty;

		public string CandidateStatus { get; set; }
			= string.Empty;
	}
}
