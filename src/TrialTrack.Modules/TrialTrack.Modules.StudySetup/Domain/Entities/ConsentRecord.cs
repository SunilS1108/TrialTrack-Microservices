using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	

	public class ConsentRecord : BaseEntity
	{
		[Required]
		public int CandidateID { get; set; }

		[Required]
		public int StudyID { get; set; }

		[Required]
		public int ConsentVerID { get; set; }

		[Required]
		public ConsentMethod Method { get; set; }

		[Required]
		public DateTime SignedDate { get; set; }

		[Required]
		public SignerRole Signer { get; set; }

		[MaxLength(500)]
		public string DocumentURI { get; set; } = string.Empty;

		[Required]
		public ConsentStatus Status { get; set; }

		// Navigation properties
		[ForeignKey(nameof(StudyID))]
		public virtual Study Study { get; set; } = null!;

		[ForeignKey(nameof(ConsentVerID))]
		public virtual ConsentVersion ConsentVersion { get; set; } = null!;
	}
}
