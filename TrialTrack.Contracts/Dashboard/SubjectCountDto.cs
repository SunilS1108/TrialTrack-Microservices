using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace TrialTrack.Contracts.Dashboard
{
	public class SubjectCountDto
	{
		[JsonPropertyName("subjectID")]
		public int SubjectID { get; set; }

		[JsonPropertyName("status")]
		public string Status { get; set; } = string.Empty;
	}
}
