using Microsoft.AspNetCore.Identity;
using TrialTrack.Modules.Identity.Domain.Entities;
using TrialTrack.SharedKernel.Enums;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Infrastructure.Seeding
{
	public static class IdentitySeeder
	{
		public static void Seed(IdentityDbContext context)
		{
			// 1. Seed Roles
			if (!context.Roles.Any())
			{
				var roles = new[] {
					"Admin", "Investigator", "Recruiter",
					"SiteCoordinator", "Nurse", "CRA",
					"DataManager", "Sponsor"
				};

				foreach (var roleName in roles)
				{
					context.Roles.Add(new IdentityRole<int>
					{
						Name = roleName,
						NormalizedName = roleName.ToUpper()
					});
				}
				context.SaveChanges();
			}

			// 2. Seed Users (20 Rows)
			if (!context.Users.Any())
			{
				var hasher = new PasswordHasher<AppUser>();
				var users = new List<AppUser>();

				var roleGroups = new List<(UserRole Role, int Count, string NamePrefix, string Pwd)>
				{
					(UserRole.Admin,           2, "Study Admin",      "Admin@123!"),
					(UserRole.Investigator,    3, "Dr. Investigator", "Invest@123!"),
					(UserRole.Recruiter,       3, "Outreach Coord",   "Recruit@123!"),
					(UserRole.SiteCoordinator, 6, "Site Manager",     "Coord@123!"),
					(UserRole.Nurse,           6, "Study Nurse",      "Nurse@123!"),
					(UserRole.CRA,             3, "CRA Monitor",      "Monitor@123!"),
					(UserRole.DataManager,     3, "Data Manager",     "Data@123!")
				};

				int phoneCounter = 1;

				foreach (var group in roleGroups)
				{
					for (int i = 1; i <= group.Count; i++)
					{
						var email = $"{group.Role.ToString().ToLower()}{i}@trialtrack.com";
						var user = new AppUser
						{
							UserName = email,
							NormalizedUserName = email.ToUpper(),
							Email = email,
							NormalizedEmail = email.ToUpper(),
							Name = $"{group.NamePrefix} {i}",
							Role = group.Role,
							Status = UserStatus.Active,
							PhoneNumber = $"555-{phoneCounter:D4}",
							EmailConfirmed = true,
							SecurityStamp = Guid.NewGuid().ToString(),
							CreatedAt = DateTime.UtcNow
						};

						// IMPORTANT: Hash the password so login works
						user.PasswordHash = hasher.HashPassword(user, group.Pwd);

						users.Add(user);
						phoneCounter++;
					}
				}

				context.Users.AddRange(users);
				context.SaveChanges();

				// 3. Assign Roles to Users in Identity Mapping Table
				foreach (var user in users)
				{
					var roleName = user.Role.ToString();
					var roleId = context.Roles.First(r => r.Name == roleName).Id;
					context.UserRoles.Add(new IdentityUserRole<int>
					{
						UserId = user.Id,
						RoleId = roleId
					});
				}
				context.SaveChanges();
			}

			// 4. Seed Audit Logs (20 Rows)
			if (!context.AuditLogs.Any())
			{
				var userIds = context.Users.Select(u => u.Id).ToList();
				var logActions = new[] { "Screening", "Consent", "Eligibility", "Data Query", "Randomization" };

				var logs = Enumerable.Range(1, 20).Select(i => new AuditLog
				{
					UserID = userIds[i % userIds.Count],
					Action = logActions[i % logActions.Length],
					Resource = "Trial_Module_v1",
					Timestamp = DateTime.UtcNow.AddHours(-i),
					Metadata = $"Action performed by User ID {userIds[i % userIds.Count]}"
				}).ToList();

				context.AuditLogs.AddRange(logs);
				context.SaveChanges();
			}
		}
	}
}