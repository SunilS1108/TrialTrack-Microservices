using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Studies
{
	public class StudyDto
	{
		public int StudyID { get; set; }
		public string ProtocolNo { get; set; } = string.Empty;
		public string Title { get; set; } = string.Empty;
		public string Phase { get; set; } = string.Empty;
		public string Indication { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Status { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
