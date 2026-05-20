using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Infrastructure.Seeding
{
    internal class VisitSeeder
    {
        public static void Seed(OperationsDbContext context)
        {
            context.Database.Migrate();

            // ── VisitPlans (12 rows — 4 per study) ───────────────────────────────────
            // StudyID 1 → Plans 1-4 | StudyID 2 → Plans 5-8 | StudyID 3 → Plans 9-12
            if (!context.VisitPlans.Any())
            {
                var plans = new List<VisitPlan>();
                for (int studyId = 1; studyId <= 3; studyId++)
                {
                    plans.Add(new VisitPlan { StudyID = studyId, Name = "Screening",    WindowStartDay = -14, WindowEndDay =  0, RequiredFlag = YesNo.Yes });
                    plans.Add(new VisitPlan { StudyID = studyId, Name = "Baseline",     WindowStartDay =   0, WindowEndDay =  7, RequiredFlag = YesNo.Yes });
                    plans.Add(new VisitPlan { StudyID = studyId, Name = "Week 4",       WindowStartDay =  28, WindowEndDay = 35, RequiredFlag = YesNo.Yes });
                    plans.Add(new VisitPlan { StudyID = studyId, Name = "End of Study", WindowStartDay =  84, WindowEndDay = 91, RequiredFlag = YesNo.No  });
                }
                context.VisitPlans.AddRange(plans);
                context.SaveChanges();
            }

            // ── Visits ────────────────────────────────────────────────────────────────
            // 2 visits per Active/Enrolled subject (skip Completed = every 5th)
            // SubjectIDs 1-60; Study1=1-20, Study2=21-40, Study3=41-60
            // PlanBase: Study1→1, Study2→5, Study3→9
            if (!context.Visits.Any())
            {
                var visits = new List<Visit>();
                for (int subjectId = 1; subjectId <= 60; subjectId++)
                {
                    // (subjectId-1) % 5 == 4 → Completed — skip
                    if ((subjectId - 1) % 5 == 4) continue;

                    int studyId  = subjectId <= 20 ? 1 : subjectId <= 40 ? 2 : 3;
                    int planBase = (studyId - 1) * 4 + 1;

                    visits.Add(new Visit
                    {
                        SubjectID     = subjectId,
                        VisitPlanID   = planBase,
                        ScheduledDate = DateTime.UtcNow.AddDays(-14),
                        ActualDate    = DateTime.UtcNow.AddDays(-14),
                        Outcome       = VisitOutcome.Completed,
                        Status        = VisitStatus.Locked
                    });
                    visits.Add(new Visit
                    {
                        SubjectID     = subjectId,
                        VisitPlanID   = planBase + 1,
                        ScheduledDate = DateTime.UtcNow.AddDays(7),
                        ActualDate    = null,
                        Outcome       = VisitOutcome.Rescheduled,
                        Status        = VisitStatus.Open
                    });
                }
                context.Visits.AddRange(visits);
                context.SaveChanges();
            }

            // ── DataLogs ─────────────────────────────────────────────────────────────
            // Seed 20 data logs mapped to visit IDs 1-20 (all valid after the above)
            if (!context.DataLogs.Any())
            {
                var forms   = new[] { "Vital Signs", "Medical History", "Dose Log", "Physical Exam", "Lab Results" };
                var sources = Enum.GetValues(typeof(LogSource)).Cast<LogSource>().ToArray();
                var statuses = Enum.GetValues(typeof(LogStatus)).Cast<LogStatus>().ToArray();

                var logs = Enumerable.Range(1, 20).Select(i => new DataLog
                {
                    VisitID     = i,
                    FormName    = forms[i % forms.Length],
                    Source      = sources[i % sources.Length],
                    Status      = statuses[i % statuses.Length],
                    EnteredDate = DateTime.UtcNow.AddDays(-i)
                }).ToList();

                context.DataLogs.AddRange(logs);
                context.SaveChanges();
            }
        }
    }
}
