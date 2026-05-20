using System;
using System.Collections.Generic;
using System.Text;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Application.DTOs
{
	public class CreateContactAttemptRequest
	{
	public int CandidateID { get; set; }
	public ContactChannel Channel { get; set; }
    public OutreachOutcome Outcome { get; set; }
	public string Notes { get; set; } = string.Empty;
	}
}
