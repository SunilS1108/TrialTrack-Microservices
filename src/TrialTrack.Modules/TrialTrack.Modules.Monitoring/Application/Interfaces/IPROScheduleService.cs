using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

public interface IPROScheduleService
{
	// CREATE
	Task<int> CreateScheduleAsync(
		int subjectId,
		DateTime enrollmentDate,
		string instrument,
		ProFrequency frequency,
		int durationDays
	);

	// READ – existing
	Task<IEnumerable<PROSchedule>> GetSchedulesBySubjectAsync(int subjectId);
	Task<PROSchedule> GetScheduleDetailsAsync(int proSchedId);

	// ✅ READ – newly added (maps to controller GETs)
	Task<IEnumerable<PROSchedule>> GetAllSchedulesAsync();
	Task<IEnumerable<PROSchedule>> GetSchedulesByDateAsync(DateTime date);
	Task<IEnumerable<PROSchedule>> GetSchedulesByStatusAsync(ProScheduleStatus status);

	// UPDATE
	Task UpdateScheduleAsync(int proSchedId, UpdateProScheduleDto dto);

	// DELETE
	Task DeleteScheduleAsync(int proSchedId);
}