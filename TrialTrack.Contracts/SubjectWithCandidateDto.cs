using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Subjects
{
	public class SubjectWithCandidateDto
	{
		public int SubjectID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;
		public int CandidateID { get; set; }
		public string CandidateName { get; set; } = string.Empty;

		public int StudyID { get; set; }
		public string EnrollmentDate { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}