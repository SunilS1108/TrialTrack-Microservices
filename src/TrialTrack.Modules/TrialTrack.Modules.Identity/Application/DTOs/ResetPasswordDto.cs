using System.ComponentModel.DataAnnotations;

namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class ResetPasswordDto
	{
		[Required]
		public int UserId { get; set; }          // int

		[Required]
		public string Token { get; set; } = string.Empty;

		[Required]
		[MinLength(8)]
		public string NewPassword { get; set; } = string.Empty;
	}
}