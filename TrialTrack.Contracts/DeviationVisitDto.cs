using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class DeviationVisitDto
	{
		public int DeviationID { get; set; }
		public int SubjectID { get; set; }
		public int VisitID { get; set; }

		// from StudySetup via HTTP
		public string SubjectCode { get; set; } = string.Empty;

		// from Visit — same DB
		public DateTime? VisitScheduledDate { get; set; }
		public DateTime? VisitActualDate { get; set; }
		public string VisitOutcome { get; set; } = string.Empty;
		public string VisitStatus { get; set; } = string.Empty;

		// deviation own fields
		public string Type { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Impact { get; set; } = string.Empty;
		public DateTime Date { get; set; }
		public string ReportedBy { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
