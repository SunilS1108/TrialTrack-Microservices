// TrialTrack.Contracts/Operations/LabResultByStudySiteDto.cs

namespace TrialTrack.Contracts
{
	public class LabResultByStudySiteDto
	{
		// ── LabResult own fields ──────────────────────────
		public int LabResID { get; set; }
		public int SubjectID { get; set; }
		public int VisitID { get; set; }
		public string Analyte { get; set; } = string.Empty;
		public double Value { get; set; }
		public string Units { get; set; } = string.Empty;
		public string RefRangeJSON { get; set; } = string.Empty;
		public string Flag { get; set; } = string.Empty;
		public DateTime CollectedDate { get; set; }
		public DateTime? ReportedDate { get; set; }
		public string SourceURI { get; set; } = string.Empty;

		// ── Enriched from Enrollment module ──────────────
		// These come from SubjectPublicDto via
		// GetSubjectsByStudyAndSiteAsync
		public string SubjectCode { get; set; } = string.Empty;
		public string SubjectStatus { get; set; } = string.Empty;
		public int StudyID { get; set; }
		public int SiteID { get; set; }
		public DateTime EnrollmentDate { get; set; }
	}
}