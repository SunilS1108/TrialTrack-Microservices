using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using TrialTrack.Modules.Monitoring.Infrastructure.HttpClients;
using TrialTrack.Modules.Monitoring.Infrastructure.Repositories;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Services
{
	public class NotificationService : INotificationService
	{
		private readonly INotificationRepository _repository;
		private readonly OperationsHttpClient _operationsClient;
		private readonly ConsentHttpClient _consentClient;
		private readonly SafetyHttpClient _safetyClient;
		private readonly QueryHttpClient _queryClient;
		private readonly RecruitmentHttpClient _recruitmentClient;
		private readonly StudySetupHttpClient _studySetupClient;

		public NotificationService(
			INotificationRepository repository,
			OperationsHttpClient operationsClient,
			ConsentHttpClient consentClient,
			SafetyHttpClient safetyClient,
			QueryHttpClient queryClient,
			RecruitmentHttpClient recruitmentClient,
			StudySetupHttpClient studySetupClient)
		{
			_repository = repository;
			_operationsClient = operationsClient;
			_consentClient = consentClient;
			_safetyClient = safetyClient;
			_queryClient = queryClient;
			_recruitmentClient = recruitmentClient;
			_studySetupClient = studySetupClient;
		}

		// ── CRUD ──────────────────────────────────────────────

		public async Task AddAsync(Notification n)
		{
			await _repository.AddAsync(n);
			await _repository.SaveChangesAsync();
		}

		public async Task AddRangeAsync(IEnumerable<Notification> notifications)
		{
			await _repository.AddRangeAsync(notifications);
			await _repository.SaveChangesAsync();
		}

		public Task<List<Notification>> GetByUserIdAsync(int userId)
			=> _repository.GetByUserIdAsync(userId);

		public Task<List<Notification>> GetUnreadByUserIdAsync(int userId)
			=> _repository.GetUnreadByUserIdAsync(userId);

		public Task<List<Notification>> GetByCategoryAsync(int userId, NotificationCategory category)
			=> _repository.GetByCategoryAsync(userId, category);

		public Task<List<Notification>> GetBySubjectIdAsync(int subjectId)
			=> _repository.GetBySubjectIdAsync(subjectId);

		public async Task MarkAsReadAsync(int id)
		{
			await _repository.MarkAsReadAsync(id);
			await _repository.SaveChangesAsync();
		}

		public async Task MarkAllAsReadAsync(int userId)
		{
			await _repository.MarkAllAsReadAsync(userId);
			await _repository.SaveChangesAsync();
		}

		public async Task DismissAsync(int id)
		{
			await _repository.DismissAsync(id);
			await _repository.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			await _repository.DeleteAsync(id);
			await _repository.SaveChangesAsync();
		}

		// ── GENERATORS ───────────────────────────────────────

		public async Task GenerateAllNotificationsAsync()
		{
			await GenerateVisitNotificationsAsync();
			await GenerateConsentNotificationsAsync();
			await GenerateAENotificationsAsync();
			await GenerateQueryNotificationsAsync();
			await GenerateCampaignNotificationsAsync();
		}

		// ── Visit ─────────────────────────────────────────────
		public async Task GenerateVisitNotificationsAsync()
		{
			try
			{
				var visits = await _operationsClient.GetVisitsAsync();
				if (visits == null || !visits.Any()) return;

				var targetUserIds = new[] { 9, 10, 11, 12, 13, 14 };
				var notifications = new List<Notification>();
				var now = DateTime.UtcNow;

				foreach (var visit in visits)
				{
					var daysUntil = (visit.ScheduledDate.Date - now.Date).TotalDays;

					string message;
					if (daysUntil < 0)
						message = $"Visit critically overdue for Subject {visit.SubjectID} — was scheduled {Math.Abs((int)daysUntil)} day(s) ago";
					else if (daysUntil <= 1)
						message = $"Visit due tomorrow for Subject {visit.SubjectID} — scheduled {visit.ScheduledDate:dd MMM yyyy}";
					else if (daysUntil <= 2)
						message = $"Visit due in the next 24-48 hours for Subject {visit.SubjectID}";
					else
						continue;

					foreach (var userId in targetUserIds)
					{
						var existing = await _repository.GetByCategoryAsync(
							userId, NotificationCategory.Visit);

						bool alreadyNotified = existing.Any(n =>
							n.Message.Contains($"Subject {visit.SubjectID}") &&
							n.CreatedDate.Date == now.Date);

						if (alreadyNotified) continue;

						notifications.Add(new Notification
						{
							UserID = userId,
							SubjectID = visit.SubjectID,
							Category = NotificationCategory.Visit,
							Status = NotificationStatus.Unread,
							Message = message,
							CreatedDate = now
						});
					}
				}

				if (notifications.Any())
				{
					await _repository.AddRangeAsync(notifications);
					await _repository.SaveChangesAsync();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[VisitNotification] Error: {ex.Message}");
			}
		}

		// ── Consent ───────────────────────────────────────────
		public Task GenerateConsentNotificationsAsync() => Task.CompletedTask;

		// ── AE ────────────────────────────────────────────────
		public async Task GenerateAENotificationsAsync()
		{
			try
			{
				var aes = await _operationsClient.GetAEsAsync();
				if (aes == null || !aes.Any()) return;

				var targetUserIds = new[] { 3, 4, 5, 15, 16, 17 };
				var notifications = new List<Notification>();
				var now = DateTime.UtcNow;

				foreach (var ae in aes)
				{
					var isSAE = ae.Serious == EventYesNo.Yes;
					var message = isSAE
						? $"SAE follow-up required for Subject {ae.SubjectID} — {ae.EventTerm}"
						: $"AE follow-up due for Subject {ae.SubjectID} — {ae.EventTerm} ({ae.Severity})";

					foreach (var userId in targetUserIds)
					{
						var existing = await _repository.GetByCategoryAsync(
							userId, NotificationCategory.AE);

						bool alreadyNotified = existing.Any(n =>
							n.Message.Contains($"Subject {ae.SubjectID}") &&
							n.Message.Contains(ae.EventTerm) &&
							n.CreatedDate.Date == now.Date);

						if (alreadyNotified) continue;

						notifications.Add(new Notification
						{
							UserID = userId,
							SubjectID = ae.SubjectID,
							Category = NotificationCategory.AE,
							Status = NotificationStatus.Unread,
							Message = message,
							CreatedDate = now
						});
					}
				}

				if (notifications.Any())
				{
					await _repository.AddRangeAsync(notifications);
					await _repository.SaveChangesAsync();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[AENotification] Error: {ex.Message}");
			}
		}

		// ── Query ─────────────────────────────────────────────
		public async Task GenerateQueryNotificationsAsync()
		{
			try
			{
				var queries = await _operationsClient.GetQueriesAsync();
				if (queries == null || !queries.Any()) return;

				var targetUserIds = new[] { 3, 4, 5, 15, 16, 17, 18, 19, 20 };
				var notifications = new List<Notification>();
				var now = DateTime.UtcNow;

				foreach (var query in queries)
				{
					var message = query.Status == QueryStatus.Open
						? $"Data query pending for Subject {query.SubjectID} — raised by {query.RaisedBy}"
						: $"Query answered for Subject {query.SubjectID} — awaiting closure";

					foreach (var userId in targetUserIds)
					{
						var existing = await _repository.GetByCategoryAsync(
							userId, NotificationCategory.Query);

						bool alreadyNotified = existing.Any(n =>
							n.Message.Contains($"Subject {query.SubjectID}") &&
							n.CreatedDate.Date == now.Date);

						if (alreadyNotified) continue;

						notifications.Add(new Notification
						{
							UserID = userId,
							SubjectID = query.SubjectID,
							Category = NotificationCategory.Query,
							Status = NotificationStatus.Unread,
							Message = message,
							CreatedDate = now
						});
					}
				}

				if (notifications.Any())
				{
					await _repository.AddRangeAsync(notifications);
					await _repository.SaveChangesAsync();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[QueryNotification] Error: {ex.Message}");
			}
		}

		// ── Campaign ──────────────────────────────────────────
		public async Task GenerateCampaignNotificationsAsync()
		{
			try
			{
				var campaigns = await _recruitmentClient.GetCampaignsAsync();
				if (campaigns == null || !campaigns.Any()) return;

				var adminIds = new[] { 1, 2 };
				var recruiterIds = new[] { 6, 7, 8 };
				var notifications = new List<Notification>();

				foreach (var campaign in campaigns)
				{
					foreach (var userId in adminIds)
					{
						var existing = await _repository.GetByCategoryAsync(
							userId, NotificationCategory.Recruitment);

						bool alreadyNotified = existing.Any(n =>
							n.Message.Contains(campaign.CampaignName));

						if (alreadyNotified) continue;

						notifications.Add(new Notification
						{
							UserID = userId,
							SubjectID = null,
							Category = NotificationCategory.Recruitment,
							Status = NotificationStatus.Unread,
							Message = $"Campaign '{campaign.CampaignName}' created for Study {campaign.StudyID}",
							CreatedDate = DateTime.UtcNow
						});
					}

					foreach (var userId in recruiterIds)
					{
						var existing = await _repository.GetByCategoryAsync(
							userId, NotificationCategory.Recruitment);

						bool alreadyNotified = existing.Any(n =>
							n.Message.Contains(campaign.CampaignName));

						if (alreadyNotified) continue;

						notifications.Add(new Notification
						{
							UserID = userId,
							SubjectID = null,
							Category = NotificationCategory.Recruitment,
							Status = NotificationStatus.Unread,
							Message = $"Campaign '{campaign.CampaignName}' is Active — follow up with candidates",
							CreatedDate = DateTime.UtcNow
						});
					}
				}

				if (notifications.Any())
				{
					await _repository.AddRangeAsync(notifications);
					await _repository.SaveChangesAsync();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[CampaignNotification] Error: {ex.Message}");
			}
		}

		// ── Stubs ─────────────────────────────────────────────
		public Task TestGetVisitsFromOperationsAsync() => Task.CompletedTask;
		public Task TestGetAEsFromOperationsAsync() => Task.CompletedTask;

		// ── Live Notifications (from teammate) ────────────────
		public async Task<List<Notification>> GetLiveNotificationsForUserAsync(int userId)
		{
			var liveAlerts = new List<Notification>();

			var visits = await _operationsClient.GetVisitsAsync();
			if (visits == null || !visits.Any()) return liveAlerts;

			var openVisits = visits
				.Where(v => string.Equals(v.Status, "Open",
					StringComparison.OrdinalIgnoreCase)).ToList();

			var subjectIds = openVisits.Select(v => v.SubjectID).Distinct().ToList();

			var piMapping = await _studySetupClient
				.GetPiUserIdsForSubjectsAsync(subjectIds);

			foreach (var v in openVisits)
			{
				if (piMapping.TryGetValue(v.SubjectID.ToString(), out int assignedPiId)
					&& assignedPiId == userId)
				{
					liveAlerts.Add(new Notification
					{
						UserID = userId,
						SubjectID = v.SubjectID,
						Category = NotificationCategory.Visit,
						Message = $"Live Alert: Visit for Subject {v.SubjectID} is Open",
						CreatedDate = DateTime.UtcNow,
						Status = NotificationStatus.Unread
					});
				}
			}

			return liveAlerts.OrderByDescending(n => n.CreatedDate).ToList();
		}
	}
}