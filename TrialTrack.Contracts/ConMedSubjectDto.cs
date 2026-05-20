using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class ConMedSubjectDto
	{
		public int ConMedID { get; set; }
		public int SubjectID { get; set; }
		public string SubjectCode { get; set; } = string.Empty;  // ← from StudySetup
		public string SubjectStatus { get; set; } = string.Empty; // ← from StudySetup
		public string DrugName { get; set; } = string.Empty;
		public double Dose { get; set; }
		public string Unit { get; set; } = string.Empty;
		public string Frequency { get; set; } = string.Empty;
		public string Route { get; set; } = string.Empty;
		public string Indication { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public string Status { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
