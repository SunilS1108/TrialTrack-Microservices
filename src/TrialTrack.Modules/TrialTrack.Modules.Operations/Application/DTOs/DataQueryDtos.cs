using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.DTOs
{
	public record DataQueryDto(
		int QueryID,
		int SubjectID,
		int VisitID,
		string FieldRef,
		string Question,
		string RaisedBy,
		DateTime RaisedDate,
		string Response,
		string RespondedBy,
		DateTime? RespondedDate,
		string Status,
		DateTime CreatedAt,
		DateTime? UpdatedAt
	);

	public record CreateDataQueryDto(
		[Required] int SubjectID,
		[Required] int VisitID,
		[MaxLength(100)] string FieldRef,
		[Required] string Question,
		[MaxLength(150)] string RaisedBy,
		[Required] DateTime RaisedDate,
		[Required] QueryStatus Status
	);

	public record UpdateDataQueryDto(
		string Response,
		[MaxLength(150)] string RespondedBy,
		DateTime? RespondedDate,
		[Required] QueryStatus Status
	);
}
