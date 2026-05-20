using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Consent
{
	public class ConsentRecordWithCandidateDto
	{
		public int ConsentID { get; set; }
		public int CandidateID { get; set; }
		public string CandidateName { get; set; } = string.Empty;
		public int StudyID { get; set; }
		public string Method { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
