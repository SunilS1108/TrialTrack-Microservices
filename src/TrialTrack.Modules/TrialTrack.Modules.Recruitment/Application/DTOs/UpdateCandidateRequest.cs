namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
	public class UpdateCandidateRequest
	{
		public int? CampaignID { get; set; }
		public string Name { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string ContactInfo { get; set; }
		public string ReferralSource { get; set; }
		public bool ConsentToContact { get; set; }
		public string Status { get; set; }
	}
}