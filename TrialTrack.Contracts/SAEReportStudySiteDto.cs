using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class SAEReportStudySiteDto
	{
		public int SAEID { get; set; }
		public int AEID { get; set; }
		public int SubjectID { get; set; }
		public DateTime ReportedDate { get; set; }
		public int ReporterUserID { get; set; }
		public string RegulatoryRef { get; set; } = string.Empty;
		public string ActionsTaken { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public int StudyID { get; set; }
		public string ProtocolNo { get; set; } = string.Empty;
		public string StudyTitle { get; set; } = string.Empty;
		public string StudyStatus { get; set; } = string.Empty;
		public int SiteID { get; set; }
		public string SiteCode { get; set; } = string.Empty;
		public string SiteName { get; set; } = string.Empty;
		public string SiteStatus { get; set; } = string.Empty;
	}
}
