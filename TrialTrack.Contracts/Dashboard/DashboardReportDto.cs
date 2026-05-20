using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class DashboardReportDto
	{
		public string Scope { get; set; } = string.Empty;
		public DateTime GeneratedDate { get; set; }
		public RecruitmentFunnelDto RecruitmentFunnel { get; set; } = new();
		public VisitAdherenceDto VisitAdherence { get; set; } = new();
		public SafetyMetricsDto SafetyMetrics { get; set; } = new();
		public QueryMetricsDto QueryMetrics { get; set; } = new();
		public DeviationMetricsDto DeviationMetrics { get; set; } = new();
	}

	public class RecruitmentFunnelDto
	{
		public int TotalContactAttempts { get; set; }
		public int TotalPreScreened { get; set; }
		public int TotalScreened { get; set; }
		public int TotalEnrolled { get; set; }
		public int ScreenFailCount { get; set; }
	}

	public class VisitAdherenceDto
	{
		public int TotalVisits { get; set; }
		public int CompletedVisits { get; set; }
		public int MissedVisits { get; set; }
		public string CompletionRate { get; set; } = string.Empty;
	}

	public class SafetyMetricsDto
	{
		public int TotalAEs { get; set; }
		public int TotalSAEs { get; set; }
		public int MildAEs { get; set; }
		public int ModerateAEs { get; set; }
		public int SevereAEs { get; set; }
	}

	public class QueryMetricsDto
	{
		public int TotalQueries { get; set; }
		public int OpenQueries { get; set; }
		public int AnsweredQueries { get; set; }
		public int ClosedQueries { get; set; }
	}

	public class DeviationMetricsDto
	{
		public int TotalDeviations { get; set; }
		public int OpenDeviations { get; set; }
		public int ResolvedDeviations { get; set; }
		public int MajorDeviations { get; set; }
		public int MinorDeviations { get; set; }
	}
}
