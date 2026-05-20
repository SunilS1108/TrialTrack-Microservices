using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Seeding
{
    internal class RandomizationSeeder
    {
        public static void Seed(StudySetupDbContext context)
        {
            context.Database.Migrate();

            // ── Subjects (60 rows — 10 per site, 6 sites) ───────────────────────────
            // Sites 1,2 → Study 1 | Sites 3,4 → Study 2 | Sites 5,6 → Study 3
            // Status cycles: Enrolled, Active, Active, Active, Completed (per 5)
            if (!context.Subjects.Any())
            {
                var statusCycle = new[]
                {
                    SubjectStatus.Enrolled,
                    SubjectStatus.Active,
                    SubjectStatus.Active,
                    SubjectStatus.Active,
                    SubjectStatus.Completed
                };

                var subjects = new List<Subject>();

                for (int siteId = 1; siteId <= 6; siteId++)
                {
                    int studyId = siteId <= 2 ? 1 : siteId <= 4 ? 2 : 3;

                    for (int i = 1; i <= 10; i++)
                    {
                        subjects.Add(new Subject
                        {
                            StudyID        = studyId,
                            SiteID         = siteId,
                            CandidateID    = ((siteId - 1) * 10) + i,
                            SubjectCode    = $"S{studyId}-{siteId:D2}-{i:D3}",
                            EnrollmentDate = DateTime.UtcNow.AddDays(-30 + i),
                            Status         = statusCycle[(i - 1) % 5]
                        });
                    }
                }

                context.Subjects.AddRange(subjects);
                context.SaveChanges();
            }

            // ── RandomizationRefs (one per subject) ──────────────────────────────────
            // Study 1 Arms: 1,2,3 | Study 2 Arms: 4,5,6 | Study 3 Arms: 7,8,9
            if (!context.RandomizationRefs.Any())
            {
                var subjectList = context.Subjects
                    .AsNoTracking()
                    .OrderBy(s => s.Id)
                    .ToList();

                var refs = subjectList.Select(s => new RandomizationRef
                {
                    StudyID      = s.StudyID,
                    SubjectID    = s.Id,
                    ArmID        = ((s.StudyID - 1) * 3) + ((s.Id % 3) + 1),
                    Method       = RandomizationMethod.Block,
                    AllocatedDate = s.EnrollmentDate,
                    SequenceRef  = $"SEQ-{s.SubjectCode}"
                }).ToList();

                context.RandomizationRefs.AddRange(refs);
                context.SaveChanges();
            }
        }
    }
}
