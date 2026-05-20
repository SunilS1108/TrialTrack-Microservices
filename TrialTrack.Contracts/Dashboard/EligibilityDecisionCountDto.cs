using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Dashboard
{
	public class EligibilityDecisionCountDto
	{
		public int DecisionID { get; set; }
		public string Decision { get; set; } = string.Empty;
	}
}
