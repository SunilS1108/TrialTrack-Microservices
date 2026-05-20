using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class ScreeningCountDto
	{
		public int ScreeningID { get; set; }
		public string Status { get; set; } = string.Empty;
	}
}
