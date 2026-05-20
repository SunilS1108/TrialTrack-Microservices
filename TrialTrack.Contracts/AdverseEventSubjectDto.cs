using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class AdverseEventSubjectDto
	{
		public int AdverseEventID { get; set; }
		public int SubjectID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;
		public string SubjectStatus { get; set; } = string.Empty;
		public DateTime OnsetDate { get; set; }
		public string EventTerm { get; set; } = string.Empty;
		public string Severity { get; set; } = string.Empty;
		public string Serious { get; set; } = string.Empty;
		public string Causality { get; set; } = string.Empty;
		public string Outcome { get; set; } = string.Empty;
		public string Narrative { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
