using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class RegisterDto
	{
		[Required]
		[MaxLength(150)]
		public string Name { get; set; } = string.Empty;

		[Required]
		[EmailAddress]
		public string Email { get; set; } = string.Empty;

		[Required]
		[MinLength(8)]
		public string Password { get; set; } = string.Empty;

		[MaxLength(20)]
		public string Phone { get; set; } = string.Empty;

		[Required]
		[JsonConverter(typeof(JsonStringEnumConverter))]
		public UserRole Role { get; set; }
	}
}