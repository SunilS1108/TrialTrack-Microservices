using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class LabResultVisitDto
	{
		public int LabResID { get; set; }
		public int SubjectID { get; set; }
		public int VisitID { get; set; }
		public double Value { get; set; }
		public string Unit { get; set; } = string.Empty;
		public string RefRangeJSON { get; set; } = string.Empty;
		public string Flag { get; set; } = string.Empty;
		public DateTime CollectedDate { get; set; }
		public DateTime? ReportedDate { get; set; }
		public string SourceURI { get; set; } = string.Empty;
		public DateTime? VisitScheduledDate { get; set; }
		public DateTime? VisitActualDate { get; set; }
		public string VisitOutcome { get; set; } = string.Empty;
		public string VisitStatus { get; set; } = string.Empty;
		public int VisitPlanID { get; set; }
	}
}
