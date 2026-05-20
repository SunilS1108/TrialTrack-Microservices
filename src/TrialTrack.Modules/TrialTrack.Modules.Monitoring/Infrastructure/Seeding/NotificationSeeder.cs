using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Seeding
{
	internal class NotificationSeeder
	{
		public static void Seed(MonitoringDbContext context)
		{
			context.Database.Migrate();

			// Only seed if Admin (userId=1) doesn't have AE notifications yet
			if (!context.Notifications.Any(n => n.UserID == 1 && n.Category == NotificationCategory.AE))
			{
				var notifications = new List<Notification>();
				var now = DateTime.UtcNow;

				// ── Admin: Visit + Consent + AE + Query ───────────────────
				foreach (var userId in new[] { 1, 2 })
				{
					notifications.AddRange(new[]
					{
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.Visit,   Status = NotificationStatus.Unread,    Message = "Visit V2 due tomorrow for Subject 1",                    CreatedDate = now.AddHours(-1)  },
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.Visit,   Status = NotificationStatus.Read,      Message = "Visit critically overdue for Subject 2",                 CreatedDate = now.AddHours(-5)  },
						new Notification { UserID = userId, SubjectID = 3, Category = NotificationCategory.Consent, Status = NotificationStatus.Unread,    Message = "Re-consent required for Subject 3 — protocol v2",        CreatedDate = now.AddHours(-2)  },
						new Notification { UserID = userId, SubjectID = 4, Category = NotificationCategory.Consent, Status = NotificationStatus.Read,      Message = "Consent form updated for Subject 4",                     CreatedDate = now.AddHours(-8)  },
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.AE,      Status = NotificationStatus.Unread,    Message = "New Serious AE reported for Subject 1",                  CreatedDate = now.AddHours(-3)  },
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.AE,      Status = NotificationStatus.Read,      Message = "AE follow-up due for Subject 2",                         CreatedDate = now.AddHours(-10) },
						new Notification { UserID = userId, SubjectID = 3, Category = NotificationCategory.Query,   Status = NotificationStatus.Unread,    Message = "Data query pending response for Subject 3",              CreatedDate = now.AddHours(-4)  },
						new Notification { UserID = userId, SubjectID = 4, Category = NotificationCategory.Query,   Status = NotificationStatus.Read,      Message = "Query resolved for Subject 4",                           CreatedDate = now.AddHours(-12) },
					});
				}

				// ── Investigator: AE + Query ──────────────────────────────
				foreach (var userId in new[] { 3, 4, 5 })
				{
					notifications.AddRange(new[]
					{
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.Consent, Status = NotificationStatus.Unread,    Message = "Re-consent required for Subject 1 — protocol v2",        CreatedDate = now.AddHours(-2)  },
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.Consent, Status = NotificationStatus.Read,      Message = "Consent form signed by Subject 2",                       CreatedDate = now.AddHours(-6)  },
						new Notification { UserID = userId, SubjectID = 3, Category = NotificationCategory.AE,      Status = NotificationStatus.Unread,    Message = "New Serious AE reported for Subject 3 — review required", CreatedDate = now.AddHours(-1)  },
						new Notification { UserID = userId, SubjectID = 4, Category = NotificationCategory.AE,      Status = NotificationStatus.Read,      Message = "AE follow-up due for Subject 4",                         CreatedDate = now.AddHours(-9)  },
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.AE,      Status = NotificationStatus.Dismissed, Message = "SAE narrative submitted for Subject 1",                  CreatedDate = now.AddHours(-24) },
					});
				}

				// ── Recruiter: Recruitment ────────────────────────────────
				foreach (var userId in new[] { 6, 7, 8 })
				{
					notifications.AddRange(new[]
					{
						new Notification { UserID = userId, SubjectID = null, Category = NotificationCategory.Recruitment, Status = NotificationStatus.Unread,    Message = "Recruitment target reached for October campaign",  CreatedDate = now.AddHours(-3)  },
						new Notification { UserID = userId, SubjectID = null, Category = NotificationCategory.Recruitment, Status = NotificationStatus.Read,      Message = "New candidate referred from Campaign 2",           CreatedDate = now.AddHours(-7)  },
						new Notification { UserID = userId, SubjectID = null, Category = NotificationCategory.Recruitment, Status = NotificationStatus.Unread,    Message = "5 candidates pending pre-screen follow-up",        CreatedDate = now.AddHours(-12) },
						new Notification { UserID = userId, SubjectID = null, Category = NotificationCategory.Recruitment, Status = NotificationStatus.Dismissed, Message = "Campaign October closed successfully",             CreatedDate = now.AddHours(-48) },
					});
				}

				// ── SiteCoordinator: Visit + Consent ──────────────────────
				foreach (var userId in new[] { 9, 10, 11, 12, 13, 14 })
				{
					notifications.AddRange(new[]
					{
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.Visit,   Status = NotificationStatus.Unread,    Message = "Visit due in the next 24-48 hours for Subject 1",        CreatedDate = now.AddHours(-2)  },
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.Visit,   Status = NotificationStatus.Read,      Message = "Follow-up visit scheduled for Subject 2",               CreatedDate = now.AddHours(-6)  },
						new Notification { UserID = userId, SubjectID = 3, Category = NotificationCategory.Visit,   Status = NotificationStatus.Unread,    Message = "Visit critically overdue for Subject 3",                 CreatedDate = now.AddHours(-1)  },
						new Notification { UserID = userId, SubjectID = 4, Category = NotificationCategory.Consent, Status = NotificationStatus.Unread,    Message = "Re-consent required for Subject 4",                      CreatedDate = now.AddHours(-3)  },
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.Consent, Status = NotificationStatus.Read,      Message = "Consent form updated — please review with Subject 1",    CreatedDate = now.AddHours(-10) },
					});
				}

				// ── Nurse: Visit + Consent ────────────────────────────────
				foreach (var userId in new[] { 15, 16, 17, 18, 19, 20 })
				{
					notifications.AddRange(new[]
					{
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.Visit,   Status = NotificationStatus.Unread,    Message = "Visit V3 due tomorrow for Subject 2",                    CreatedDate = now.AddHours(-1)  },
						new Notification { UserID = userId, SubjectID = 3, Category = NotificationCategory.Visit,   Status = NotificationStatus.Read,      Message = "Missed visit for Subject 3 — reschedule required",       CreatedDate = now.AddHours(-5)  },
						new Notification { UserID = userId, SubjectID = 4, Category = NotificationCategory.Consent, Status = NotificationStatus.Unread,    Message = "Consent re-sign needed for Subject 4",                   CreatedDate = now.AddHours(-2)  },
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.Consent, Status = NotificationStatus.Dismissed, Message = "eConsent submitted by Subject 1",                        CreatedDate = now.AddHours(-36) },
					});
				}

				// ── CRA: AE + Query ───────────────────────────────────────
				foreach (var userId in new[] { 21, 22, 23 })
				{
					notifications.AddRange(new[]
					{
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.AE,    Status = NotificationStatus.Unread,    Message = "New SAE reported for Subject 1 — immediate review",       CreatedDate = now.AddHours(-1)  },
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.AE,    Status = NotificationStatus.Unread,    Message = "AE follow-up overdue for Subject 2",                      CreatedDate = now.AddHours(-3)  },
						new Notification { UserID = userId, SubjectID = 3, Category = NotificationCategory.AE,    Status = NotificationStatus.Read,      Message = "AE resolved for Subject 3",                               CreatedDate = now.AddHours(-8)  },
						new Notification { UserID = userId, SubjectID = 4, Category = NotificationCategory.Query, Status = NotificationStatus.Unread,    Message = "Data query pending for Subject 4 — field: Visit Date",    CreatedDate = now.AddHours(-2)  },
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.Query, Status = NotificationStatus.Read,      Message = "Query answered by site for Subject 1",                    CreatedDate = now.AddHours(-6)  },
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.Query, Status = NotificationStatus.Dismissed, Message = "Query closed for Subject 2",                              CreatedDate = now.AddHours(-24) },
					});
				}

				// ── DataManager: Query ────────────────────────────────────
				foreach (var userId in new[] { 24, 25, 26 })
				{
					notifications.AddRange(new[]
					{
						new Notification { UserID = userId, SubjectID = 1, Category = NotificationCategory.Query, Status = NotificationStatus.Unread,    Message = "3 queries aging beyond 7 days — action required",         CreatedDate = now.AddHours(-1)  },
						new Notification { UserID = userId, SubjectID = 2, Category = NotificationCategory.Query, Status = NotificationStatus.Unread,    Message = "Data query raised for Subject 2 — visit date mismatch",   CreatedDate = now.AddHours(-4)  },
						new Notification { UserID = userId, SubjectID = 3, Category = NotificationCategory.Query, Status = NotificationStatus.Read,      Message = "Query response received for Subject 3",                   CreatedDate = now.AddHours(-10) },
						new Notification { UserID = userId, SubjectID = 4, Category = NotificationCategory.Query, Status = NotificationStatus.Dismissed, Message = "Query closed for Subject 4",                              CreatedDate = now.AddHours(-48) },
					});
				}

				context.Notifications.AddRange(notifications);
				context.SaveChanges();
			}
		}
	}
}