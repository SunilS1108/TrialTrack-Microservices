using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Services
{
	public class PROScheduleService : IPROScheduleService
	{
		private readonly IPROScheduleRepository _repository;

		public PROScheduleService(IPROScheduleRepository repository)
		{
			_repository = repository;
		}

		// ✅ CREATE
		public async Task<int> CreateScheduleAsync(
			int subjectId,
			DateTime enrollmentDate,
			string instrument,
			ProFrequency frequency,
			int durationDays)
		{
			var schedule = new PROSchedule
			{
				SubjectID = subjectId,
				Instrument = instrument ?? "General PRO",
				Frequency = frequency,
				StartDate = enrollmentDate,
				EndDate = enrollmentDate.AddDays(durationDays > 0 ? durationDays : 30),
				Status = ProScheduleStatus.Missing
			};

			await _repository.AddAsync(schedule);
			return schedule.Id;
		}

		// ✅ READ – Get all (default listing)
		public async Task<IEnumerable<PROSchedule>> GetAllSchedulesAsync()
		{
			return await _repository.GetAllAsync();
		}

		// ✅ READ – Get by Subject ID
		public async Task<IEnumerable<PROSchedule>> GetSchedulesBySubjectAsync(int subjectId)
		{
			return await _repository.GetBySubjectAsync(subjectId);
		}

		// ✅ READ – Get by input date
		public async Task<IEnumerable<PROSchedule>> GetSchedulesByDateAsync(DateTime date)
		{
			return await _repository.GetByDateAsync(date);
		}

		// ✅ READ – Get by status
		public async Task<IEnumerable<PROSchedule>> GetSchedulesByStatusAsync(ProScheduleStatus status)
		{
			return await _repository.GetByStatusAsync(status);
		}

		// ✅ READ – Details by Schedule ID
		public async Task<PROSchedule> GetScheduleDetailsAsync(int proSchedId)
		{
			var schedule = await _repository.GetByIdAsync(proSchedId);
			if (schedule == null)
				throw new ArgumentException("Schedule not found");

			return schedule;
		}

		// ✅ UPDATE – Status only
		public async Task UpdateScheduleAsync(int proSchedId, UpdateProScheduleDto dto)
		{
			var schedule = await _repository.GetByIdAsync(proSchedId);
			if (schedule == null)
				throw new ArgumentException($"Schedule {proSchedId} not found.");

			if (dto.Instrument != null)
				schedule.Instrument = dto.Instrument;

			if (dto.Frequency.HasValue)
				schedule.Frequency = dto.Frequency.Value;

			if (dto.EndDate.HasValue)
			{
				if (dto.EndDate.Value <= schedule.StartDate)
					throw new InvalidOperationException(
						"EndDate must be after StartDate.");
				schedule.EndDate = dto.EndDate.Value;
			}

			if (dto.Status.HasValue)
			{
				if (dto.Status.Value == ProScheduleStatus.Received
					&& DateTime.UtcNow.Date < schedule.EndDate.Date)
					throw new InvalidOperationException(
						"Cannot mark as Received before the schedule end date.");
				schedule.Status = dto.Status.Value;
			}

			await _repository.UpdateAsync(schedule);
			await _repository.SaveChangesAsync();
		}


		// ✅ DELETE
		public async Task DeleteScheduleAsync(int proSchedId)
		{
			await _repository.DeleteAsync(proSchedId);
		}
	}
}