using System;
using System.ComponentModel.DataAnnotations;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	public class ConMed : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		[MaxLength(150)]
		public string DrugName { get; set; } = string.Empty;

		[Required]
		public double Dose { get; set; }

		[MaxLength(50)]
		public string Unit { get; set; } = string.Empty;

		[MaxLength(100)]
		public string Frequency { get; set; } = string.Empty;

		[MaxLength(100)]
		public string Route { get; set; } = string.Empty;

		public string Indication { get; set; } = string.Empty;

		[Required]
		public DateTime StartDate { get; set; }

		public DateTime? EndDate { get; set; }

		[Required]
		public ConMedStatus Status { get; set; }
	}
}