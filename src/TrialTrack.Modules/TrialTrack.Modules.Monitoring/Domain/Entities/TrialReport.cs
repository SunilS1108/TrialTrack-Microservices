using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TrialTrack.SharedKernel;

namespace TrialTrack.Modules.Monitoring.Domain.Entities
{
	public class TrialReport : BaseEntity
	{
		[Required]
		[MaxLength(50)]
		public string Scope { get; set; } = string.Empty;

		public string MetricsJSON { get; set; } = string.Empty;

		[Required]
		public DateTime GeneratedDate { get; set; }
	}
}
