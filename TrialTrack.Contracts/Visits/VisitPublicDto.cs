using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Visits
{
	public class VisitPublicDto
	{
		public int VisitID { get; set; }
		public int SubjectID { get; set; }
		public int VisitPlanID { get; set; }
		public DateTime ScheduledDate { get; set; }
		public DateTime? ActualDate { get; set; }
		public string Outcome { get; set; }
			= string.Empty;
		public string Notes { get; set; }
			= string.Empty;
		public string Status { get; set; }
			= string.Empty;
	}
}
