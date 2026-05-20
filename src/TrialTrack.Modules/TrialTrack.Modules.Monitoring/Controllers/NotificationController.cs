using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Application.Services;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using TrialTrack.SharedKernel.Auth;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Controllers
{
	[ApiController]
	[Route("api/notifications")]
	[Authorize]
	public class NotificationsController : ControllerBase
	{
		private readonly INotificationService _service;
		private readonly NotificationSchedulerService _scheduler;

		public NotificationsController(
			INotificationService service,
			NotificationSchedulerService scheduler)
		{
			_service = service;
			_scheduler = scheduler;
		}

		// =========================
		// CREATE — system/senior roles only
		// =========================

		[HttpPost]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<IActionResult> Create([FromBody] Notification notification)
		{
			await _service.AddAsync(notification);
			return Ok(notification);
		}

		[HttpPost("bulk")]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<IActionResult> CreateBulk(
			[FromBody] IEnumerable<Notification> notifications)
		{
			await _service.AddRangeAsync(notifications);
			return Ok(notifications);
		}

		[HttpPost("bulk-create")]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<IActionResult> CreateBulkFromDto(
			[FromBody] IEnumerable<NotificationCreateDto> dtos)
		{
			var notifications = dtos.Select(d => new Notification
			{
				UserID = d.UserID,
				SubjectID = d.SubjectID,
				Message = d.Message,
				Category = Enum.Parse<NotificationCategory>(d.Category),
				Status = Enum.Parse<NotificationStatus>(d.Status),
				CreatedDate = d.CreatedDate
			});

			await _service.AddRangeAsync(notifications);
			return Ok(new { message = "Notifications created successfully" });
		}

		// =========================
		// READ — recipient-only
		// =========================

		// GET /api/notifications/{userId} — only the recipient (or Admin) can see
		[HttpGet("{userId}")]
		public async Task<IActionResult> GetByUser(int userId)
		{
			if (userId != User.GetUserId() && !User.IsAdmin()) return Forbid();
			var result = await _service.GetByUserIdAsync(userId);
			return Ok(result);
		}

		[HttpGet("user/{userId}/unread")]
		public async Task<IActionResult> GetUnreadByUser(int userId)
		{
			if (userId != User.GetUserId() && !User.IsAdmin()) return Forbid();
			var result = await _service.GetUnreadByUserIdAsync(userId);
			return Ok(result);
		}

		[HttpGet("user/{userId}/category/{category}")]
		public async Task<IActionResult> GetByCategory(
			int userId,
			NotificationCategory category)
		{
			if (userId != User.GetUserId() && !User.IsAdmin()) return Forbid();
			var result = await _service.GetByCategoryAsync(userId, category);
			return Ok(result);
		}

		// GET /api/notifications/subject/{subjectId} — return only this user's
		// notifications about the given subject. Admin sees all.
		[HttpGet("subject/{subjectId}")]
		public async Task<IActionResult> GetBySubject(int subjectId)
		{
			var result = await _service.GetBySubjectIdAsync(subjectId);
			if (!User.IsAdmin())
			{
				var me = User.GetUserId();
				result = result.Where(n => n.UserID == me).ToList();
			}
			return Ok(result);
		}

		// =========================
		// UPDATE — recipient marks own as read; Admin can mark any
		// =========================

		[HttpPost("mark-read/{id}")]
		public async Task<IActionResult> MarkAsRead(int id)
		{
			if (!User.IsAdmin())
			{
				var notifs = await _service.GetByUserIdAsync(User.GetUserId());
				if (notifs.All(n => n.Id != id)) return Forbid();
			}
			await _service.MarkAsReadAsync(id);
			return NoContent();
		}

		[HttpPut("user/{userId}/read-all")]
		public async Task<IActionResult> MarkAllAsRead(int userId)
		{
			if (userId != User.GetUserId() && !User.IsAdmin()) return Forbid();
			await _service.MarkAllAsReadAsync(userId);
			return NoContent();
		}

		// =========================
		// DELETE — Admin only
		// =========================

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(int id)
		{
			await _service.DeleteAsync(id);
			return NoContent();
		}

		// =========================
		// MANUAL TRIGGER — Admin/system only
		// =========================

		[HttpPost("generate")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> GenerateNow()
		{
			await _scheduler.RunAllGeneratorsAsync();
			return Ok(new { message = "All notifications generated successfully" });
		}
	}
}
