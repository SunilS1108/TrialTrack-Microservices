using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
	public class CreateCampaignRequest
	{
		public int StudyId { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Channel { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
	}
}
