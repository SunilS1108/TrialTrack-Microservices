using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Users
{
    public class UserPublicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;   // e.g. "Investigator", "Admin"
        public string Status { get; set; } = string.Empty; // "Active" / "Inactive"
    }
}
