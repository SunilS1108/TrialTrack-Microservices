
﻿// ─────────────────────────────────────────────────────────────────────────────
// FILE: TrialTrack.Modules.Monitoring/Application/Interfaces/INotificationRepository.cs
// REPLACE entire file
// ─────────────────────────────────────────────────────────────────────────────

using System.Collections.Generic;
using System.Threading.Tasks;
﻿using System;
using System.Collections.Generic;
using System.Text;

using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{


		// Internal contract extends external contract
		public interface INotificationRepository 
		{
		// No extra methods yet
		// Later you can add internal-only methods here if needed

		Task AddAsync(Notification notification);
		Task AddRangeAsync(IEnumerable<Notification> notifications);

		// --- Read ---

		Task<List<Notification>> GetByUserIdAsync(int userId);
		Task<List<Notification>> GetUnreadByUserIdAsync(int userId);
		Task<List<Notification>> GetByCategoryAsync(int userId, NotificationCategory category);
		Task<List<Notification>> GetBySubjectIdAsync(int subjectId);


		// Update
		Task MarkAsReadAsync(int id);
		Task MarkAllAsReadAsync(int userId);
		Task DismissAsync(int id);

		// Delete
		Task DeleteAsync(int id);

		// Unit of work
		Task SaveChangesAsync();
	

		// --- Update ---
		
	}
	

}
