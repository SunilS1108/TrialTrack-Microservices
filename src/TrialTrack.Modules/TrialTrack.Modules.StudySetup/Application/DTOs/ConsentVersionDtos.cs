using System;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{

	public class ConsentVersionDtos
	{
		public int ConsentVerID { get; set; }
		public int StudyID { get; set; }
		public string VersionNo { get; set; } = string.Empty;
		public DateTime EffectiveFrom { get; set; }
		public DateTime EffectiveTo { get; set; }
		public string Language { get; set; } = string.Empty;

		// Draft | Active | Retired | Closed
		public string Status { get; set; } = string.Empty;

		// Audit fields
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
