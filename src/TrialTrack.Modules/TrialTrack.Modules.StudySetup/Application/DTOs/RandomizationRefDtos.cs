using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
	public class RandomizationRefDto
	{
		public int RandID { get; set; }
		public int StudyID { get; set; }
		public int SubjectID { get; set; }
		public int ArmID { get; set; }
		public string Method { get; set; } = string.Empty;
		public string SequenceRef { get; set; } = string.Empty;
		public DateTime AllocatedDate { get; set; }
		public string PerformedBy { get; set; } = string.Empty;
		public string EvidenceURI { get; set; } = string.Empty;
	}
}
