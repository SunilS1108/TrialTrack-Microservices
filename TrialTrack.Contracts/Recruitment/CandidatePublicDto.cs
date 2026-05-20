using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Recruitment
{
	public class CandidatePublicDto
	{
		public int CandidateID { get; set; }
		public int StudyID { get; set; }
		public string Name { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string ContactInfo { get; set; }
		public string ReferralSource { get; set; }
		public bool ConsentToContact { get; set; }
		public string Status { get; set; }   // New/PreScreen/Screening/Enrolled/ScreenFail/Withdrawn
	}
}
