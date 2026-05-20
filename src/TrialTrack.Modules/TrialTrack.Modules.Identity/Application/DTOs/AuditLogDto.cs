namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class AuditLogDto
	{
		public int Id { get; set; }              // int
		public int UserID { get; set; }          // int
		public string UserName { get; set; } = string.Empty;
		public string Action { get; set; } = string.Empty;
		public string Resource { get; set; } = string.Empty;
		public DateTime Timestamp { get; set; }
		public string Metadata { get; set; } = string.Empty;
	}
}