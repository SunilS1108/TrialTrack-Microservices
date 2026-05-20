using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Studies
{
	public class SitePublicDto
	{
		public int SiteID { get; set; }
		public string SiteCode { get; set; } = string.Empty;
		public string Name { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
