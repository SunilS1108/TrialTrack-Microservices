using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Services
{
	public class PROEntryRefService : IPROEntryRefService
	{
		private readonly IPROEntryRefRepository _repository;

		public PROEntryRefService(IPROEntryRefRepository repository)
		{
			_repository = repository;
		}

		// --------------------------------------------------
		// 1. Submit PRO Entry (Manual / Patient Driven)
		// --------------------------------------------------
		public async Task<int> SubmitProEntryAsync(
			int proScheduleId,
			string instrument,
			ProFrequency frequency,
			string rawDataJson)
		{
			var today = DateTime.UtcNow.Date;

			// Prevent duplicate submission for same day + schedule
			var exists = await _repository.EntryExistsAsync(proScheduleId, today);
			if (exists)
			{
				throw new InvalidOperationException(
					"PRO entry already exists for this schedule on this date."
				);
			}

			// Reference-only score storage (no scoring logic here)
			string scoreJson = rawDataJson;

			var entry = new PROEntryRef
			{
				ProSchedID = proScheduleId,
				OccurrenceDate = today,
				PayloadURI = $"/clinical-storage/epro/{proScheduleId}/{Guid.NewGuid()}.json",
				ScoreJSON = scoreJson,
				Status = ProEntryStatus.Received
			};

			await _repository.AddAsync(entry);
			return entry.Id;
		}

		// --------------------------------------------------
		// 2. Read Operations
		// --------------------------------------------------
		public async Task<IEnumerable<PROEntryRef>> GetEntriesBySubjectAsync(int subjectId)
		{
			return await _repository.GetBySubjectIdAsync(subjectId)
				   ?? new List<PROEntryRef>();
		}

		public async Task<IEnumerable<PROEntryRef>> GetEntriesByScheduleAsync(int proScheduleId)
		{
			return await _repository.GetByScheduleIdAsync(proScheduleId)
				   ?? new List<PROEntryRef>();
		}

		public async Task<PROEntryRef> GetEntryDetailsAsync(int entryId)
		{
			return await _repository.GetByIdAsync(entryId);
		}

		public async Task<IEnumerable<PROEntryRef>> GetEntriesByStatusAsync(ProEntryStatus status)
		{
			return await _repository.GetByStatusAsync(status);
		}

		// --------------------------------------------------
		// 3. Update Operations (CRA / Review)
		// --------------------------------------------------
		public async Task UpdateEntryAsync(int entryId, UpdateProEntryRefDto dto)
		{
			var entry = await _repository.GetByIdAsync(entryId);
			if (entry == null)
				throw new ArgumentException($"Entry {entryId} not found.");

			entry.Status = dto.Status;

			if (dto.PayloadURI != null)
				entry.PayloadURI = dto.PayloadURI;

			if (dto.ScoreJSON != null)
				entry.ScoreJSON = dto.ScoreJSON;

			await _repository.UpdateAsync(entry);
			await _repository.SaveChangesAsync();
		}

		// ── Delete ────────────────────────────────────────────────────────────
		public async Task DeleteEntryAsync(int entryId)
			=> await _repository.DeleteAsync(entryId);

		// --------------------------------------------------
		// 4. Compliance Calculation
		// --------------------------------------------------
		public async Task<decimal> GetComplianceRateAsync(int proScheduleId)
		{
			var entries = (await _repository.GetByScheduleIdAsync(proScheduleId)).ToList();
			if (!entries.Any()) return 0;

			var schedule = entries.First().PROSchedule;
			if (schedule == null)
			{
				throw new InvalidOperationException(
					"Schedule not loaded. Ensure repository includes PROSchedule."
				);
			}

			var today = DateTime.UtcNow.Date;
			var calculationEnd = today <= schedule.EndDate.Date
				? today
				: schedule.EndDate.Date;

			int expectedSlots = (calculationEnd - schedule.StartDate.Date).Days + 1;
			if (expectedSlots <= 0) return 0;

			int received = entries.Count(e => e.Status == ProEntryStatus.Received);

			return Math.Round((decimal)received / expectedSlots * 100, 2);
		}

		// --------------------------------------------------
		// 5. Missing Dates Detection
		// --------------------------------------------------
		public async Task<List<DateTime>> GetMissingDatesAsync(int proScheduleId)
		{
			var entries = (await _repository.GetByScheduleIdAsync(proScheduleId)).ToList();
			if (!entries.Any()) return new List<DateTime>();

			var schedule = entries.First().PROSchedule;
			if (schedule == null)
			{
				throw new InvalidOperationException(
					"Schedule not loaded. Ensure repository includes PROSchedule."
				);
			}

			var today = DateTime.UtcNow.Date;
			var endDate = today <= schedule.EndDate.Date ? today : schedule.EndDate.Date;

			var recordedDates = entries
				.Select(e => e.OccurrenceDate.Date)
				.ToHashSet();

			var missing = new List<DateTime>();
			for (var date = schedule.StartDate.Date; date <= endDate; date = date.AddDays(1))
			{
				if (!recordedDates.Contains(date))
				{
					missing.Add(date);
				}
			}

			return missing;
		}
	}
}
