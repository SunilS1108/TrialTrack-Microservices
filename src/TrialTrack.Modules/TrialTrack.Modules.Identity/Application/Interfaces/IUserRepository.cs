using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Application.Interfaces
{
	public interface IUserRepository
	{
		Task<IEnumerable<AppUser>> GetAllAsync();
		Task<AppUser?> GetByIdAsync(int id);        // int
		Task<AppUser?> GetByEmailAsync(string email);
		Task<bool> UpdateAsync(AppUser user);
		Task<bool> DeleteAsync(int id);             // int
	}
}