using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Monitoring.Domain.Entities;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface IDeviceDataRef
	{
		// 1. Adds a new Device Data Reference and returns the generated ID
		Task<int> AddAsync(DeviceDataRef deviceData);

		// 2. Returns all device records for a specific subject
		Task<IEnumerable<DeviceDataRef>> GetBySubjectAsync(int subjectId);

		// 3. Retrieves a specific device record by its ID
		Task<DeviceDataRef> GetByIdAsync(int deviceRefId);

		// 4. Updates an existing record
		Task UpdateAsync(DeviceDataRef deviceData);

		// 5. Deletes a specific device record
		Task DeleteAsync(int deviceRefId);
		Task SaveChangesAsync();
	}
}
