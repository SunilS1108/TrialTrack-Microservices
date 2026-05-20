using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface IDeviceDataRefService
	{
		// 1. Map to AddAsync (with business logic for Periods)
		// Returns the new ID for the created record
		Task<int> CreateDeviceReferenceAsync(int subjectId, DeviceTypeEnum type, DateTime periodStart, int durationDays);

		// 2. Map to GetBySubjectAsync
		// Retrieves all device logs/references for a specific patient
		Task<IEnumerable<DeviceDataRef>> GetDevicesBySubjectAsync(int subjectId);

		// 3. Map to GetByIdAsync
		// Retrieves the full details (including PayloadURI) of a specific record
		Task<DeviceDataRef> GetDeviceDetailsAsync(int deviceRefId);

		// 4. Map to UpdateAsync
		// Specifically for updating the status (e.g., from Pending to Syncing)
		Task UpdateDeviceAsync(int deviceRefId, UpdateDeviceDataRefDto dto);
		// 5. Map to DeleteAsync
		Task DeleteDeviceReferenceAsync(int deviceRefId);
	}
}
