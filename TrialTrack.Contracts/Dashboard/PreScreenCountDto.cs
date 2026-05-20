using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class PreScreenCountDto
	{
		public int Id { get; set; }
		public int CandidateID { get; set; }
		public string Result { get; set; } = string.Empty;
		public DateTime AssessedDate { get; set; }
	}
}
