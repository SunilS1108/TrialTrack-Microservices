using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Domain.Entities
{
	

	public class DeviceDataRef : BaseEntity
	{
		[Required]
		public int SubjectID { get; set; }

		[Required]
		public DeviceTypeEnum DeviceType { get; set; }

		[Required]
		public DateTime PeriodStart { get; set; }

		[Required]
		public DateTime PeriodEnd { get; set; }

		[MaxLength(500)]
		public string PayloadURI { get; set; } = string.Empty;

		[Required]
		public DeviceDataStatus Status { get; set; }
	}
}
