using System;
using System.ComponentModel.DataAnnotations;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
	public record CriterionCheckDto(
		int CheckID,
		int ScreeningID,
		int RuleID,
		string Result,
		string EvidenceJSON,
		DateTime CheckedDate,
		DateTime CreatedAt,
		DateTime? UpdatedAt
	);

	public record CreateCriterionCheckDto(
		[Required] int ScreeningID,
		[Required] int RuleID,
		[Required] string Result,
		string EvidenceJSON,
		[Required] DateTime CheckedDate
	);

	public record UpdateCriterionCheckDto(
		[Required] string Result,
		string EvidenceJSON,
		[Required] DateTime CheckedDate
	);
}
