using System;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
	public class SubjectDto
	{
		/// <summary>Mirror of <see cref="SubjectID"/>. Some clients read "id", others "subjectID".</summary>
		public int Id { get; set; }
		public int SubjectID { get; set; }
		public int StudyID { get; set; }
		public int SiteID { get; set; }
		public int CandidateID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;
		public DateTime EnrollmentDate { get; set; }
		public string Status { get; set; } = string.Empty;
	}

	public class CreateSubjectDto
	{
		public int StudyID { get; set; }
		public int SiteID { get; set; }
		public int CandidateID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;
		public DateTime EnrollmentDate { get; set; }
		public int Status { get; set; }
	}

	public class UpdateSubjectDto
	{
		public int SiteID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;
		public DateTime EnrollmentDate { get; set; }
		public int Status { get; set; }
	}
}