using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Operations.Visit
{
	public class CampaignNotificationDto
	{
		public int CampaignID { get; set; }

		public int StudyID { get; set; }

		public string CampaignName { get; set; } = string.Empty;

		// "New" / "Active"
		public string Status { get; set; } = string.Empty;

		// WHO should act
		public string AssignedRole { get; set; } = "Recruiter";

	}
}
