using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts
{
	public class CriterionCheckWithRuleDto
	{
		// ── CriterionCheck own fields ─────────────────
		public int CheckID { get; set; }
		public int ScreeningID { get; set; }
		public int RuleID { get; set; }
		public string Result { get; set; }
			= string.Empty;
		// "Pass" / "Fail" / "NA"

		public string EvidenceJSON { get; set; }
			= string.Empty;
		public DateTime CheckedDate { get; set; }

		// ── Enriched from EligibilityRule ─────────────
		public string RuleType { get; set; }
			= string.Empty;
		// "Inclusion" or "Exclusion"

		public string ExpressionJSON { get; set; }
			= string.Empty;
		// "Age >= 18 AND Age <= 70"

		public string Severity { get; set; }
			= string.Empty;
		// "Hard" or "Soft"

		public string RuleStatus { get; set; }
			= string.Empty;
	}
}
