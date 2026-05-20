using System;


namespace TrialTrack.Modules.Monitoring.Application.DTOs
{
	// Used for reading notifications (GET endpoints)
	public record NotificationDto(
		int Id,
		int UserID,
		int? SubjectID,
		string Message,
		string Category,
		string Status,
		DateTime CreatedDate
	);

	// Used for receiving notifications from external services (bulk-create)
	public class NotificationCreateDto
	{
		public int UserID { get; set; }
		public int? SubjectID { get; set; }
		public string Message { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public DateTime CreatedDate { get; set; }
	}
}

