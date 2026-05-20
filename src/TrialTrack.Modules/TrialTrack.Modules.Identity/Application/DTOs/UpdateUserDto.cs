using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Application.DTOs
{
	public class UpdateUserDto
	{
		[MaxLength(150)]
		public string? Name { get; set; }

		[MaxLength(20)]
		public string? Phone { get; set; }

		[JsonConverter(typeof(JsonStringEnumConverter))]
		public UserRole? Role { get; set; }
	}
}