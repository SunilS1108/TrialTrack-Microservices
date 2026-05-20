using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Seeding
{
	internal class PROSeeder
	{
		public static void Seed(MonitoringDbContext context)
		{
			context.Database.Migrate();

			// Seed PROSchedules
			if (!context.PROSchedules.Any())
			{
				var schedules = Enumerable.Range(1, 20).Select(i => new PROSchedule
				{
					SubjectID = (i % 60) + 1, // spread across all 60 subjects (10 per site)
					Instrument = (i % 4) switch
					{
						0 => "Daily Pain Diary",
						1 => "SF-36 Quality of Life",
						2 => "Sleep Quality Log",
						_ => "Depression Scale (PHQ-9)"
					},
					Frequency = (ProFrequency)(i % Enum.GetValues(typeof(ProFrequency)).Length),
					StartDate = DateTime.UtcNow.AddDays(-i * 2),
					EndDate = DateTime.UtcNow.AddDays(i * 5),
					Status = (ProScheduleStatus)(i % Enum.GetValues(typeof(ProScheduleStatus)).Length)
				}).ToList();

				context.PROSchedules.AddRange(schedules);
				context.SaveChanges();
			}

			// Seed PROEntryRefs
			if (!context.PROEntryRefs.Any())
			{
				var entries = Enumerable.Range(1, 20).Select(i => new PROEntryRef
				{
					ProSchedID = (i % 20) + 1, // link to one of the schedules
					OccurrenceDate = DateTime.UtcNow.AddDays(-i),
					Status = (ProEntryStatus)(i % Enum.GetValues(typeof(ProEntryStatus)).Length),
					ScoreJSON = i % 2 == 0 ? $"{{'pain_level': {i % 10}}}" : $"{{'qol_score': {80 + (i % 20)}}}"
				}).ToList();

				context.PROEntryRefs.AddRange(entries);
				context.SaveChanges();
			}

			// Seed DeviceDataRefs
			if (!context.DeviceDataRefs.Any())
			{
				var devices = Enumerable.Range(1, 20).Select(i => new DeviceDataRef
				{
					SubjectID = (i % 60) + 1, // spread across all 60 subjects
					DeviceType = (DeviceTypeEnum)(i % Enum.GetValues(typeof(DeviceTypeEnum)).Length),
					PeriodStart = DateTime.UtcNow.AddDays(-i * 7),
					PeriodEnd = DateTime.UtcNow.AddDays(-(i * 7) + 6),
					PayloadURI = i % 3 == 0
						? $"https://storage.trialtrack.com/data/sub00{i}/fitbit_w{i}.json"
						: string.Empty,
					Status = (DeviceDataStatus)(i % Enum.GetValues(typeof(DeviceDataStatus)).Length)
				}).ToList();

				context.DeviceDataRefs.AddRange(devices);
				context.SaveChanges();
			}
		}

	}
}
