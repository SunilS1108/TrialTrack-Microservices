using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Application.Interfaces
{
	public interface IAuditLogRepository
	{
		Task<IEnumerable<AuditLog>> GetAllAsync();
		Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId);  // int
		Task<AuditLog?> GetByIdAsync(int id);
		Task<AuditLog> CreateAsync(AuditLog log);
	}
}