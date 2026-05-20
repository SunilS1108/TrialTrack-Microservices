using System.ComponentModel.DataAnnotations;

namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class LoginDto
	{
		[Required]
		[EmailAddress]
		public string Email { get; set; } = string.Empty;

		[Required]
		public string Password { get; set; } = string.Empty;
	}
}