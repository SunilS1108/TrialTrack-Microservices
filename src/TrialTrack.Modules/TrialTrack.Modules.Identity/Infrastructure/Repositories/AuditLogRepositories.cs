using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Infrastructure.Repositories
{
	public class AuditLogRepository : IAuditLogRepository
	{
		private readonly IdentityDbContext _context;

		public AuditLogRepository(IdentityDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<AuditLog>> GetAllAsync()
			=> await _context.AuditLogs
				.Include(a => a.AppUser)
				.OrderByDescending(a => a.Timestamp)
				.ToListAsync();

		public async Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId) // int
			=> await _context.AuditLogs
				.Include(a => a.AppUser)
				.Where(a => a.UserID == userId)
				.OrderByDescending(a => a.Timestamp)
				.ToListAsync();

		public async Task<AuditLog?> GetByIdAsync(int id)
			=> await _context.AuditLogs
				.Include(a => a.AppUser)
				.FirstOrDefaultAsync(a => a.Id == id);

		public async Task<AuditLog> CreateAsync(AuditLog log)
		{
			log.Timestamp = DateTime.UtcNow;
			_context.AuditLogs.Add(log);
			await _context.SaveChangesAsync();
			return log;
		}
	}
}