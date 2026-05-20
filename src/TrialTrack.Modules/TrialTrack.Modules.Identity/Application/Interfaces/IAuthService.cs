using TrialTrack.Modules.Identity.Application.DTOs;

namespace TrialTrack.Modules.Identity.Application.Interfaces
{
	public interface IAuthService
	{
		Task<AuthResponseDto?> LoginAsync(LoginDto dto);
		Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken);
		Task<bool> LogoutAsync(int userId);           // int
		Task<bool> ForgotPasswordAsync(string email);
		Task<bool> ResetPasswordAsync(ResetPasswordDto dto);
	}
}