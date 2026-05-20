using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class VisitCountDto
	{
		public int VisitID { get; set; }
		public string Outcome { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
