using System;
using System.ComponentModel.DataAnnotations;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
	public record EligibilityDecisionDto(
		int DecisionID,
		int ScreeningID,
		int InvestigatorID,
		string Decision,
		string Reason,
		DateTime DecidedDate,
		string SignatureRef,
		DateTime CreatedAt,
		DateTime? UpdatedAt
	);

	public record CreateEligibilityDecisionDto(
		[Required] int ScreeningID,
		[Required] int InvestigatorID,
		[Required] string Decision,
		string Reason,
		[Required] DateTime DecidedDate,
		[MaxLength(255)] string SignatureRef
	);

	public record UpdateEligibilityDecisionDto(
		[Required] int InvestigatorID,
		[Required] string Decision,
		string Reason,
		[Required] DateTime DecidedDate,
		[MaxLength(255)] string SignatureRef
	);
}
