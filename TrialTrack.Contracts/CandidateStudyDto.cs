using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class CandidateStudyDto
	{
		public int CandidateID { get; set; }
		public int StudyID { get; set; }
		public string StudyTitle { get; set; } = string.Empty; // ← from StudySetup
		public string Name { get; set; } = string.Empty;
		public DateTime DOB { get; set; }
		public string Gender { get; set; } = string.Empty;
		public string ContactInfo { get; set; } = string.Empty;
		public string ReferralSource { get; set; } = string.Empty;
		public bool ConsentToContact { get; set; }
		public string Status { get; set; } = string.Empty;
	}
}
