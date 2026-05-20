using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Domain.Entities
{


	public class Candidate : BaseEntity


	{

		[Required]
		public int StudyID { get; set; }

		public int? CampaignID { get; set; }

		[ForeignKey(nameof(CampaignID))]
		public virtual Campaign? Campaign { get; set; }

		[Required]
		[MaxLength(150)]
		public string Name { get; set; } = string.Empty;

		[Required]
		public DateTime DOB { get; set; }

		[MaxLength(20)]
		public string Gender { get; set; } = string.Empty;

		public string ContactInfo { get; set; } = string.Empty;

		public string ReferralSource { get; set; } = string.Empty;

		[Required]
		public bool ConsentToContact { get; set; }

		[Required]
		public CandidateStatus Status { get; set; }

		
		public virtual ICollection<ContactAttempt> ContactAttempts { get; set; } = new List<ContactAttempt>();
		public virtual ICollection<PreScreen> PreScreens { get; set; } = new List<PreScreen>();
	}
}
