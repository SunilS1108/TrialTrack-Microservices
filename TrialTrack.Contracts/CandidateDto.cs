using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Candidates
{
	public class CandidateDto
	{
		public int CandidateID { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
