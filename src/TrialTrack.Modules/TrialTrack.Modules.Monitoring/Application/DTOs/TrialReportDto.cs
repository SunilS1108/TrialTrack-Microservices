using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrialTrack.Modules.Monitoring.Application.DTOs
{
	public record TrialReportDto(
		int ReportID,
		string Scope,
		string MetricsJSON,
		DateTime GeneratedDate,
		DateTime CreatedAt,
		DateTime? UpdatedAt
	);

	public record CreateTrialReportDto(
		[Required][MaxLength(50)] string Scope,
		string MetricsJSON,
		[Required] DateTime GeneratedDate
	);

	public record UpdateTrialReportDto(
		[Required][MaxLength(50)] string Scope,
		string MetricsJSON,
		[Required] DateTime GeneratedDate
	);
}
