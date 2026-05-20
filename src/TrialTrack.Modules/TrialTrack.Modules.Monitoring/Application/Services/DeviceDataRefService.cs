using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Services
{
	public class DeviceDataRefService : IDeviceDataRefService
	{
		
		
			private readonly IDeviceDataRef _repository;

			public DeviceDataRefService(IDeviceDataRef repository)
			{
				_repository = repository;
			}

			// --- 1. ISubjectDevice Implementation (Shared Kernel Bridge) ---
			// This is called automatically when a subject is enrolled
			public async Task ScheduleDeviceSubjectAsync(int subjectId, DateTime enrollmentDate)
			{
				var deviceRef = new DeviceDataRef
				{
					SubjectID = subjectId,
					DeviceType = DeviceTypeEnum.Fitbit, // Default starting device
					PeriodStart = enrollmentDate,
					PeriodEnd = enrollmentDate.AddDays(30), // Default 30-day window
					Status = DeviceDataStatus.Received,
					PayloadURI = string.Empty
				};

				await _repository.AddAsync(deviceRef);
			}

			// --- 2. IDeviceDataRefService Implementation (Module Logic) ---

			public async Task<int> CreateDeviceReferenceAsync(int subjectId, DeviceTypeEnum type, DateTime periodStart, int durationDays)
			{
				var deviceRef = new DeviceDataRef
				{
					SubjectID = subjectId,
					DeviceType = type,
					PeriodStart = periodStart,
					// Logic: If duration is 0 or less, default to 30 days
					PeriodEnd = periodStart.AddDays(durationDays > 0 ? durationDays : 30),
					Status = DeviceDataStatus.Received,
					PayloadURI = string.Empty
				};

				return await _repository.AddAsync(deviceRef);
			}

			public async Task<IEnumerable<DeviceDataRef>> GetDevicesBySubjectAsync(int subjectId)
			{
				return await _repository.GetBySubjectAsync(subjectId);
			}

			public async Task<DeviceDataRef> GetDeviceDetailsAsync(int deviceRefId)
			{
				var deviceData = await _repository.GetByIdAsync(deviceRefId);
				if (deviceData == null)
					throw new ArgumentException($"Device record {deviceRefId} not found.");

				return deviceData;
			}

		public async Task UpdateDeviceAsync(int deviceRefId, UpdateDeviceDataRefDto dto)
		{
			var device = await _repository.GetByIdAsync(deviceRefId);
			if (device == null)
				throw new ArgumentException($"Device record {deviceRefId} not found.");

			device.Status = dto.Status;

			if (dto.PayloadURI != null)
				device.PayloadURI = dto.PayloadURI;

			await _repository.UpdateAsync(device);
			await _repository.SaveChangesAsync();
		}

		public async Task DeleteDeviceReferenceAsync(int deviceRefId)
			{
				await _repository.DeleteAsync(deviceRefId);
			}

		
		
	}
}
