using System.Collections.Generic;
using System.Threading.Tasks;

using TrialTrack.Contracts.Operations.Visit;

using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface INotificationService
	{

		// ── CRUD ──────────────────────────────────────────────
		Task AddAsync(Notification notification);
		Task AddRangeAsync(IEnumerable<Notification> notifications);

		// ---------- READ ----------
		Task<List<Notification>> GetByUserIdAsync(int userId);
		Task<List<Notification>> GetUnreadByUserIdAsync(int userId);
		Task<List<Notification>> GetByCategoryAsync(int userId, NotificationCategory category);
		Task<List<Notification>> GetBySubjectIdAsync(int subjectId);

		Task MarkAsReadAsync(int id);
		Task MarkAllAsReadAsync(int userId);
		Task DismissAsync(int id);
		Task DeleteAsync(int id);

		// ── GENERATORS ───────────────────────────────────────
		Task GenerateVisitNotificationsAsync();
		Task GenerateConsentNotificationsAsync();
		Task GenerateAENotificationsAsync();
		Task GenerateQueryNotificationsAsync();
		Task GenerateCampaignNotificationsAsync();
		Task GenerateAllNotificationsAsync();

		// ── TEMP / TEST METHODS (to satisfy callers) ─────────
		Task TestGetVisitsFromOperationsAsync();
		Task TestGetAEsFromOperationsAsync();
		// ---------- UPDATE ----------
		
	}
}