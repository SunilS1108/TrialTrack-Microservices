using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class DataQueryVisitDto
	{
		public int QueryID { get; set; }
		public int SubjectID { get; set; }
		public int VisitID { get; set; }

		// from StudySetup via HTTP
		public string SubjectCode { get; set; } = string.Empty;

		// from Visit — same DB
		public DateTime? VisitScheduledDate { get; set; }
		public DateTime? VisitActualDate { get; set; }
		public string VisitOutcome { get; set; } = string.Empty;
		public string VisitStatus { get; set; } = string.Empty;

		// data query own fields
		public string FieldRef { get; set; } = string.Empty;
		public string Question { get; set; } = string.Empty;
		public string RaisedBy { get; set; } = string.Empty;
		public DateTime RaisedDate { get; set; }
		public string Response { get; set; } = string.Empty;
		public string RespondedBy { get; set; } = string.Empty;
		public DateTime? RespondedDate { get; set; }
		public string Status { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
