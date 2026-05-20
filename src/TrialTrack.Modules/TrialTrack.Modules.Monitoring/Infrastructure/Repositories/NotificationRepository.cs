using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Repositories
{
	public class NotificationRepository : INotificationRepository
	{
		private readonly MonitoringDbContext _context;

		public NotificationRepository(MonitoringDbContext context)
		{
			_context = context;
		}

		public async Task AddAsync(Notification notification)
			=> await _context.Notifications.AddAsync(notification);

		public async Task AddRangeAsync(IEnumerable<Notification> notifications)
			=> await _context.Notifications.AddRangeAsync(notifications);

		public async Task<List<Notification>> GetByUserIdAsync(int userId)
			=> await _context.Notifications
				.Where(n => n.UserID == userId)
				.OrderByDescending(n => n.CreatedDate)
				.ToListAsync();

		public async Task<List<Notification>> GetUnreadByUserIdAsync(int userId)
			=> await _context.Notifications
				.Where(n => n.UserID == userId && n.Status == NotificationStatus.Unread)
				.OrderByDescending(n => n.CreatedDate)
				.ToListAsync();

		public async Task<List<Notification>> GetByCategoryAsync(
			int userId, NotificationCategory category)
			=> await _context.Notifications
				.Where(n => n.UserID == userId && n.Category == category)
				.OrderByDescending(n => n.CreatedDate)
				.ToListAsync();

		public async Task<List<Notification>> GetBySubjectIdAsync(int subjectId)
			=> await _context.Notifications
				.Where(n => n.SubjectID == subjectId)
				.OrderByDescending(n => n.CreatedDate)
				.ToListAsync();

		public async Task MarkAsReadAsync(int id)
		{
			var n = await _context.Notifications.FindAsync(id);
			if (n != null) n.Status = NotificationStatus.Read;
		}

		public async Task MarkAllAsReadAsync(int userId)
		{
			var unread = await _context.Notifications
				.Where(n => n.UserID == userId && n.Status == NotificationStatus.Unread)
				.ToListAsync();
			foreach (var n in unread)
				n.Status = NotificationStatus.Read;
		}

		public async Task DismissAsync(int id)
		{
			var n = await _context.Notifications.FindAsync(id);
			if (n != null) n.Status = NotificationStatus.Dismissed;
		}

		public async Task DeleteAsync(int id)
		{
			var n = await _context.Notifications.FindAsync(id);
			if (n != null) _context.Notifications.Remove(n);
		}

		public async Task SaveChangesAsync()
			=> await _context.SaveChangesAsync();
	}
}