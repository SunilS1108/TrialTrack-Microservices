namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
	public class RecruitmentStatsDto
	{
		public int Total { get; set; }
		public int NewCount { get; set; }
		public int PreScreenCount { get; set; }
		public int ScreeningCount { get; set; }
		public int EnrolledCount { get; set; }
		public int ScreenFailCount { get; set; }
		public int WithdrawnCount { get; set; }
	}
}