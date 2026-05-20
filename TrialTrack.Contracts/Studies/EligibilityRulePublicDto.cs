using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Studies
{
	public class EligibilityRulePublicDto
	{
		public int RuleID { get; set; }
		public int StudyID { get; set; }
		public string RuleType { get; set; }
			= string.Empty;

		public string ExpressionJSON { get; set; }
			= string.Empty;

		public string Severity { get; set; }
			= string.Empty;

		public string Status { get; set; }
			= string.Empty;
	}
}
