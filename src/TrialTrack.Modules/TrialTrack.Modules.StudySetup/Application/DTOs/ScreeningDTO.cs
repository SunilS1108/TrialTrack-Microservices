using System;
using System.ComponentModel.DataAnnotations;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
	public record ScreeningDto(
		int ScreeningID,
		int CandidateID,
		int StudyID,
		int SiteID,
		DateTime VisitDate,
		int AssessorUserID,
		string Status,
		DateTime CreatedAt,
		DateTime? UpdatedAt
	);

	public record CreateScreeningDto(
		[Required] int CandidateID,
		[Required] int StudyID,
		[Required] int SiteID,
		[Required] DateTime VisitDate,
		[Required] int AssessorUserID,
		[Required] string Status
	);

	public record UpdateScreeningDto(
		[Required] DateTime VisitDate,
		[Required] int AssessorUserID,
		[Required] string Status
	);
}
