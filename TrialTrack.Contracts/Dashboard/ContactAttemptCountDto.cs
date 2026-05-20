using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class ContactAttemptCountDto
	{
		public int Id { get; set; }
		public int CandidateID { get; set; }
		public string Channel { get; set; } = string.Empty;
		public string Outcome { get; set; } = string.Empty;
	}
}
