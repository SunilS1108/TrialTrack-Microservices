using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Contracts.Operations.Visit
{
	
		public class AEFollowUpNotificationDto
		{
			public int AEID { get; set; }
			public int SubjectID { get; set; }

			public string EventTerm { get; set; } = string.Empty;

		   public AESeverity Severity { get; set; }

	    	public EventYesNo Serious { get; set; }
		    public string Status { get; set; } = string.Empty;

			//public string AssignedRole { get; set; } = string.Empty;
		}
	}

