namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
    public class CampaignResponseDto
    {
        public int CampaignId { get; set; }
        public int StudyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CandidateCount { get; set; }
    }
}
