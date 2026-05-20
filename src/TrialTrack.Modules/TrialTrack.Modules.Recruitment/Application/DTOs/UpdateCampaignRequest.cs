namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
    public class UpdateCampaignRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
