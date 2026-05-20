using TrialTrack.Modules.Identity.Application.DTOs;

namespace TrialTrack.Modules.Identity.Application.Interfaces
{
	public interface IUserService
	{
		Task<IEnumerable<UserDto>> GetAllUsersAsync();
		Task<UserDto?> GetUserByIdAsync(int id);         // int
		Task<UserDto?> RegisterUserAsync(RegisterDto dto);
		Task<bool> UpdateUserAsync(int id, UpdateUserDto dto);   // int
		Task<bool> LockUserAsync(int id);                // int
		Task<bool> UnlockUserAsync(int id);              // int
		Task<bool> DeactivateUserAsync(int id);          // int
	}
}