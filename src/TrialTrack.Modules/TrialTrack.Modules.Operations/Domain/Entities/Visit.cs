using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Domain.Entities
{
	

	public class Visit : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		public int VisitPlanID { get; set; }

		[Required]
		public DateTime ScheduledDate { get; set; }

		public DateTime? ActualDate { get; set; }

		[Required]
		public VisitOutcome Outcome { get; set; }

		public string Notes { get; set; } = string.Empty;

		[Required]
		public VisitStatus Status { get; set; }

		// Navigation properties
		[ForeignKey(nameof(VisitPlanID))]
		public virtual VisitPlan VisitPlan { get; set; } = null!;

		public virtual ICollection<DataLog> DataLogs { get; set; } = new List<DataLog>();
		public virtual ICollection<LabResult> LabResults { get; set; } = new List<LabResult>();
		public virtual ICollection<Deviation> Deviations { get; set; } = new List<Deviation>();
		public virtual ICollection<DataQuery> DataQueries { get; set; } = new List<DataQuery>();

	}
}
