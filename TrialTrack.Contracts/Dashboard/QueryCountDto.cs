using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class QueryCountDto
	{
		public int QueryID { get; set; }
		public string Status { get; set; } = string.Empty;
	}
}
