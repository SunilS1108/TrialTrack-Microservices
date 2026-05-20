namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
    public class CandidateResponseDto
    {
        public int CandidateId { get; set; }
        public int StudyId { get; set; }
        public int? CampaignId { get; set; }
        public string? CampaignName { get; set; }
        public string Name { get; set; }
        public DateTime Dob { get; set; }
        public string Gender { get; set; }
        public string ContactInfo { get; set; }
        public string ReferralSource { get; set; }
        public bool ConsentToContact { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
