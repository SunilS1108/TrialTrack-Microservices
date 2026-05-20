using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Domain.Entities
{
	
	public class ContactAttempt : BaseEntity
	{
		[Required]
		public int CandidateID { get; set; }

		[Required]
		public ContactChannel Channel { get; set; }

		[Required]
		public DateTime AttemptDate { get; set; }

		[Required]
		public OutreachOutcome Outcome { get; set; }

		public string Notes { get; set; } = string.Empty;

		// Navigation property
		[ForeignKey(nameof(CandidateID))]
		public virtual Candidate Candidate { get; set; } = null!;
	}
}
