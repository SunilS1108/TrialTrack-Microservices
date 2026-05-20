using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Domain.Entities
{
	

	public class Campaign : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		[MaxLength(150)]
		public string Name { get; set; } = string.Empty;

		[Required]
		public CampaignChannel Channel { get; set; }

		[Required]
		public DateTime StartDate { get; set; }

		[Required]
		public DateTime EndDate { get; set; }

		[Required]
		[MaxLength(50)]
		public string Status { get; set; } = string.Empty;

		public virtual ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
	}
}
