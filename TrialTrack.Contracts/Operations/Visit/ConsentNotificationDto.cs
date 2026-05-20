using System;

namespace TrialTrack.Contracts.Operations.Visit
{
	public class ConsentNotificationDto
	{
		public int ConsentID { get; set; }
		public int CandidateID { get; set; }
		public int StudyID { get; set; }
		public int ConsentVerID { get; set; }

		// "Expired" or "Withdrawn" — means re-consent is needed
		public string Status { get; set; } = string.Empty;

		public DateTime SignedDate { get; set; }

		// Role that should action this
		public string AssignedRole { get; set; } = "SiteCoordinator";
	}
}
