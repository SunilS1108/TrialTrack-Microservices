using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
	public record DeviationDto(
		int DeviationID,
		int SubjectID,
		int VisitID,
		string Type,
		string Description,
		string Impact,
		DateTime Date,
		string ReportedBy,
		string Status,
		DateTime CreatedAt,
		DateTime? UpdatedAt
	);

	public record CreateDeviationDto(
		[Required] int SubjectID,
		[Required] int VisitID,
		[Required] DeviationType Type,
		[Required] string Description,
		[Required] DeviationImpact Impact,
		[Required] DateTime Date,
		[MaxLength(150)] string ReportedBy,
		[Required] DeviationStatus Status
	);

	public record UpdateDeviationDto(
		[Required] DeviationType Type,
		[Required] string Description,
		[Required] DeviationImpact Impact,
		[Required] DateTime Date,
		[MaxLength(150)] string ReportedBy,
		[Required] DeviationStatus Status
	);

}
