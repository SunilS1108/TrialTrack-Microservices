using System;
using System.Collections.Generic;
using System.Text;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
	public class CreatePreScreenRequest
	{
		public int CandidateID { get; set; }

		public string QuestionnaireJSON { get; set; } = string.Empty;
		public int Score { get; set; }
		public PreScreenResult Result { get; set; }
	}
}
