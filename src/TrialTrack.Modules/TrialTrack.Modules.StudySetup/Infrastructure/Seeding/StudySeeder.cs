using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Seeding
{
    internal class StudySeeder
    {
        public static void Seed(StudySetupDbContext context)
        {
            context.Database.Migrate();

            // ── Studies (3 rows) ────────────────────────────────────────────────────
            if (!context.Studies.Any())
            {
                var studies = new List<Study>
                {
                    new() { ProtocolNo = "PRT-1001", Title = "Cardiac Safety Trial",      Phase = StudyPhase.II,  Indication = "Cardiology", StartDate = DateTime.UtcNow.AddMonths(-6), EndDate = DateTime.UtcNow.AddMonths(12), Status = "Active" },
                    new() { ProtocolNo = "PRT-1002", Title = "Oncology Drug Phase III",   Phase = StudyPhase.III, Indication = "Oncology",   StartDate = DateTime.UtcNow.AddMonths(-6), EndDate = DateTime.UtcNow.AddMonths(12), Status = "Active" },
                    new() { ProtocolNo = "PRT-1003", Title = "Diabetes Prevention Study", Phase = StudyPhase.II,  Indication = "Diabetes",   StartDate = DateTime.UtcNow.AddMonths(-6), EndDate = DateTime.UtcNow.AddMonths(12), Status = "Active" },
                };
                context.Studies.AddRange(studies);
                context.SaveChanges();
            }

            // ── Sites (6 rows — 2 per study) ────────────────────────────────────────
            if (!context.Sites.Any())
            {
                var sites = new List<Site>
                {
                    // Study 1
                    new() { StudyID = 1, SiteCode = "SITE-01", Name = "Mayo Clinic",     PIUserID = 3, Status = "Active", AddressJSON = "{}" },
                    new() { StudyID = 1, SiteCode = "SITE-02", Name = "Johns Hopkins",   PIUserID = 3, Status = "Active", AddressJSON = "{}" },
                    // Study 2
                    new() { StudyID = 2, SiteCode = "SITE-03", Name = "Cleveland Clinic", PIUserID = 4, Status = "Active", AddressJSON = "{}" },
                    new() { StudyID = 2, SiteCode = "SITE-04", Name = "UCSF Health",      PIUserID = 4, Status = "Active", AddressJSON = "{}" },
                    // Study 3
                    new() { StudyID = 3, SiteCode = "SITE-05", Name = "MD Anderson",      PIUserID = 5, Status = "Active", AddressJSON = "{}" },
                    new() { StudyID = 3, SiteCode = "SITE-06", Name = "Stanford Health",  PIUserID = 5, Status = "Active", AddressJSON = "{}" },
                };
                context.Sites.AddRange(sites);
                context.SaveChanges();
            }

            // ── StudyArms (9 rows — 3 per study) ─────────────────────────────────────
            if (!context.StudyArms.Any())
            {
                var arms = new List<StudyArm>();
                for (int studyId = 1; studyId <= 3; studyId++)
                {
                    arms.Add(new StudyArm { StudyID = studyId, ArmName = "Active Drug",  AllocationRatio = "50", Status = "Active"   });
                    arms.Add(new StudyArm { StudyID = studyId, ArmName = "Placebo",      AllocationRatio = "50", Status = "Active"   });
                    arms.Add(new StudyArm { StudyID = studyId, ArmName = "Control",      AllocationRatio = "50", Status = "Inactive" });
                }
                context.StudyArms.AddRange(arms);
                context.SaveChanges();
            }

            // ── EligibilityRules (9 rows — 3 per study) ──────────────────────────────
            if (!context.EligibilityRules.Any())
            {
                var rules = new List<EligibilityRule>();
                for (int studyId = 1; studyId <= 3; studyId++)
                {
                    rules.Add(new EligibilityRule { StudyID = studyId, RuleType = RuleType.Inclusion, Severity = RuleSeverity.Hard, Status = "Active", ExpressionJSON = "{\"field\":\"age\",\"operator\":\">=\",\"value\":18}" });
                    rules.Add(new EligibilityRule { StudyID = studyId, RuleType = RuleType.Inclusion, Severity = RuleSeverity.Soft, Status = "Active", ExpressionJSON = "{\"field\":\"bmi\",\"operator\":\"<=\",\"value\":35}" });
                    rules.Add(new EligibilityRule { StudyID = studyId, RuleType = RuleType.Exclusion, Severity = RuleSeverity.Hard, Status = "Active", ExpressionJSON = "{\"field\":\"pregnant\",\"operator\":\"==\",\"value\":true}" });
                }
                context.EligibilityRules.AddRange(rules);
                context.SaveChanges();
            }
        }
    }
}
