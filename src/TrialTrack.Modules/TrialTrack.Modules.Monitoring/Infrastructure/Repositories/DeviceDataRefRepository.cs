using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Repositories
{
	public class DeviceDataRefRepository : IDeviceDataRef
	{
		
			private readonly MonitoringDbContext _context;

			public DeviceDataRefRepository(MonitoringDbContext context)
			{
				_context = context;
			}

			// 1. Adds a new Device Data Reference and returns the generated ID
			public async Task<int> AddAsync(DeviceDataRef deviceData)
			{
				await _context.DeviceDataRefs.AddAsync(deviceData);
				await _context.SaveChangesAsync();

				// Return the ID that SQL Server generated
				return deviceData.Id;
			}

			// 2. Returns all device records for a specific subject
			public async Task<IEnumerable<DeviceDataRef>> GetBySubjectAsync(int subjectId)
			{
				return await _context.DeviceDataRefs
					.Where(d => d.SubjectID == subjectId)
					.ToListAsync();
			}

			// 3. Retrieves a specific device record by its ID
			public async Task<DeviceDataRef> GetByIdAsync(int deviceRefId)
			{
				var deviceData = await _context.DeviceDataRefs.FindAsync(deviceRefId);

				if (deviceData == null)
					throw new KeyNotFoundException($"Device data reference with ID {deviceRefId} not found");

				return deviceData;
			}

			// 4. Updates an existing record (e.g., updating PayloadURI or Status)
			public async Task UpdateAsync(DeviceDataRef deviceData)
			{
				_context.DeviceDataRefs.Update(deviceData);
				await _context.SaveChangesAsync();
			}

			// 5. Deletes a specific device record
			public async Task DeleteAsync(int deviceRefId)
			{
				var deviceData = await _context.DeviceDataRefs.FindAsync(deviceRefId);
				if (deviceData != null)
				{
					_context.DeviceDataRefs.Remove(deviceData);
					await _context.SaveChangesAsync();
				}
			}
		public async Task SaveChangesAsync()
	   => await _context.SaveChangesAsync();
	}
	}


