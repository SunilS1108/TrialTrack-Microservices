using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Domain.Entities
{
	

	public class PreScreen : BaseEntity
	{
		[Required]
		public int CandidateID { get; set; }

		public string QuestionnaireJSON { get; set; } = string.Empty;

		public int Score { get; set; }

		[Required]
		public PreScreenResult Result { get; set; }

		[Required]
		public DateTime AssessedDate { get; set; }

		// Navigation property
		[ForeignKey(nameof(CandidateID))]
		public virtual Candidate Candidate { get; set; } = null!;
	}
}
