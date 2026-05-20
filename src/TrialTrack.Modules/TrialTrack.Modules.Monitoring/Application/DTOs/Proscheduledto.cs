using System;
using System.ComponentModel.DataAnnotations;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.DTOs
{
	// ✅ Read DTO (used for GET responses)
	public record ProScheduleDto(
		 int ProSchedID,
		 int SubjectID,
	  string Instrument,
	  ProFrequency Frequency,
	  DateTime StartDate,
	  DateTime EndDate,
	  ProScheduleStatus Status
	);

	// ✅ Create DTO (used for POST)
	public record CreateProScheduleDto(
		[Required] int SubjectID,

		[Required] DateTime EnrollmentDate,

		[Required]
		[MaxLength(100)]
		string Instrument,

		[Required] ProFrequency Frequency,

		[Required]
		[Range(1, 365)]
		int DurationDays
	);

	// ✅ Update DTO (used for PUT)
	public record UpdateProScheduleDto(
	   [MaxLength(100)] string? Instrument,
	   ProFrequency? Frequency,
	   DateTime? EndDate,
	   ProScheduleStatus? Status
   );

	public record ProEntryRefDto(
		 int Id,
		 int ProSchedID,
		 DateTime OccurrenceDate,
		 string? PayloadURI,
		 string? ScoreJSON,
		 ProEntryStatus Status
	 );

	public record UpdateProEntryRefDto(
		[Required] ProEntryStatus Status,
		string? PayloadURI,
		string? ScoreJSON
	);

	// ── DeviceDataRef DTOs ───────────────────────────────────────────────────

	public record DeviceDataRefDto(
		int Id,
		int SubjectID,
		string DeviceType,
		DateTime PeriodStart,
		DateTime PeriodEnd,
		string? PayloadURI,
		string Status
	);

	public record UpdateDeviceDataRefDto(
		DeviceDataStatus Status,
		string? PayloadURI
	);


}
