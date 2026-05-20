using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class DeviationCountDto
	{
		public int DeviationID { get; set; }
		public string Type { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
