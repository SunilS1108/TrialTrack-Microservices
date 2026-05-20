using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class LabResultSubjectDto
	{
		public int LabResultID { get; set; }
		public int SubjectID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;
		public string SubjectStatus { get; set; } = string.Empty;
		public int VisitID { get; set; }
		public string Analyte { get; set; } = string.Empty;
		public double Value { get; set; }
		public string Unit { get; set; } = string.Empty;
		public string RefRangeJSON { get; set; } = string.Empty;
		public string Flag { get; set; } = string.Empty;
		public DateTime CollectedDate { get; set; }
		public DateTime? ReportedDate { get; set; }
		public string SourceURI { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
