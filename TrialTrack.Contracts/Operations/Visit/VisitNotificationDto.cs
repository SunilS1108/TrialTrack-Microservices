using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Operations.Visit
{
	public class VisitNotificationDto
	{

		public int VisitID { get; set; }
		public int SubjectID { get; set; }
		public DateTime ScheduledDate { get; set; }
		public string? Status { get; set; }
		//public int PIUserID { get; set; }

	}
}
