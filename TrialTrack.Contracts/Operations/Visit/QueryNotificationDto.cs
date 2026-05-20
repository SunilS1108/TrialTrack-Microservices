using System;
using System.Collections.Generic;
using System.Text;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Contracts.Operations.Visit
{
	public class QueryNotificationDto
	{

		public int QueryID { get; set; }

		public int SubjectID { get; set; }

		// Who raised the query
		public string RaisedBy { get; set; } = string.Empty;

		public DateTime RaisedDate { get; set; }

		// Open / Answered
		public QueryStatus Status { get; set; }
		public string AssignedPerson { get; set; } = string.Empty;
	}
}
