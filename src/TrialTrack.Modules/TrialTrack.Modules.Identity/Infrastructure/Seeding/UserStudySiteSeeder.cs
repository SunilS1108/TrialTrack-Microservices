using TrialTrack.Modules.Identity.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Infrastructure.Seeding
{
    public static class UserStudySiteSeeder
    {
        public static void Seed(IdentityDbContext context)
        {
            if (context.UserStudySites.Any()) return;

            // Studies 1,2,3 | Sites: Study1→1,2  Study2→3,4  Study3→5,6
            // Bypass roles (Admin=1,2 | CRA=15,16,17 | DataManager=18,19,20) get NO rows
            // After IdentitySeeder bumps SiteCoord 3→6 and Nurse 3→6, the
            // post-Nurse roles (CRA, DataManager) shift, but their IDs
            // aren't hardcoded anywhere in this file. SiteCoord IDs are
            // now 9-14, Nurse IDs are now 15-20.
            var assignments = new List<UserStudySite>
            {
                // ── Investigators (unchanged: IDs 3, 4, 5) ──
                new() { UserID = 3, StudyID = 1, SiteID = 1, RoleInStudy = UserRole.Investigator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 3, StudyID = 1, SiteID = 2, RoleInStudy = UserRole.Investigator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },

                new() { UserID = 4, StudyID = 2, SiteID = 3, RoleInStudy = UserRole.Investigator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 4, StudyID = 2, SiteID = 4, RoleInStudy = UserRole.Investigator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },

                new() { UserID = 5, StudyID = 3, SiteID = 5, RoleInStudy = UserRole.Investigator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 5, StudyID = 3, SiteID = 6, RoleInStudy = UserRole.Investigator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },

                // ── Recruiters (unchanged: IDs 6, 7, 8) ──
                new() { UserID = 6, StudyID = 1, SiteID = 1, RoleInStudy = UserRole.Recruiter, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 6, StudyID = 1, SiteID = 2, RoleInStudy = UserRole.Recruiter, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },

                new() { UserID = 7, StudyID = 2, SiteID = 3, RoleInStudy = UserRole.Recruiter, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 7, StudyID = 2, SiteID = 4, RoleInStudy = UserRole.Recruiter, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },

                new() { UserID = 8, StudyID = 3, SiteID = 5, RoleInStudy = UserRole.Recruiter, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 8, StudyID = 3, SiteID = 6, RoleInStudy = UserRole.Recruiter, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },

                // ── SiteCoordinators (now 6 instead of 3: IDs 9-14) ──
                new() { UserID = 9,  StudyID = 1, SiteID = 1, RoleInStudy = UserRole.SiteCoordinator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 10, StudyID = 1, SiteID = 2, RoleInStudy = UserRole.SiteCoordinator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 11, StudyID = 2, SiteID = 3, RoleInStudy = UserRole.SiteCoordinator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 12, StudyID = 2, SiteID = 4, RoleInStudy = UserRole.SiteCoordinator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 13, StudyID = 3, SiteID = 5, RoleInStudy = UserRole.SiteCoordinator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 14, StudyID = 3, SiteID = 6, RoleInStudy = UserRole.SiteCoordinator, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },

                // ── Nurses (now 6 instead of 3: IDs 15-20) ──
                new() { UserID = 15, StudyID = 1, SiteID = 1, RoleInStudy = UserRole.Nurse, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 16, StudyID = 1, SiteID = 2, RoleInStudy = UserRole.Nurse, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 17, StudyID = 2, SiteID = 3, RoleInStudy = UserRole.Nurse, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 18, StudyID = 2, SiteID = 4, RoleInStudy = UserRole.Nurse, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 19, StudyID = 3, SiteID = 5, RoleInStudy = UserRole.Nurse, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
                new() { UserID = 20, StudyID = 3, SiteID = 6, RoleInStudy = UserRole.Nurse, AssignedDate = DateTime.UtcNow, Status = UserStudySiteStatus.Active },
            };

            context.UserStudySites.AddRange(assignments);
            context.SaveChanges();
        }
    }
}
