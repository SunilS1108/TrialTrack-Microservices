using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class SAEReportSubjectDto
	{
		public int SAEReportID { get; set; }
		public int AEID { get; set; }
		public int SubjectID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;
		public string SubjectStatus { get; set; } = string.Empty;
		public DateTime ReportedDate { get; set; }
		public int ReporterUserID { get; set; }
		public string RegulatoryRef { get; set; } = string.Empty;
		public string ActionsTaken { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
