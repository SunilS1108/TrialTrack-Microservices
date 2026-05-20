using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Seeding
{
	internal class ScreeningSeeder
	{
		public static void Seed(StudySetupDbContext context)
		{
			context.Database.Migrate();

			// Seed Screenings
			if (!context.Screenings.Any())
			{
				var statuses = Enum.GetValues(typeof(ScreeningStatus)).Cast<ScreeningStatus>().ToArray();

				// Cycle through all 6 sites so every site gets screenings.
				// 20 screenings / 6 sites = 3-4 per site, all 3 studies covered.
				//   Sites 1, 2 → Study 1
				//   Sites 3, 4 → Study 2
				//   Sites 5, 6 → Study 3
				var screenings = Enumerable.Range(1, 20).Select(i =>
				{
					int siteIdx     = (i - 1) % 6;                              // 0..5
					int studyId     = (siteIdx / 2) + 1;                        // 1..3
					int siteId      = siteIdx + 1;                              // 1..6
					int candidateId = ((studyId - 1) * 10) + ((i - 1) / 6) + 1; // within study

					return new Screening
					{
						CandidateID    = candidateId,
						StudyID        = studyId,
						SiteID         = siteId,
						VisitDate      = DateTime.UtcNow.AddDays(-i * 2),
						AssessorUserID = (i % 5) + 1,
						Status         = statuses[i % statuses.Length]
					};
				}).ToList();

				context.Screenings.AddRange(screenings);
				context.SaveChanges();
			}

			// Load actual ScreeningIDs (identity may not start at 1 after previous failed attempts)
			var screeningIds = context.Screenings
				.AsNoTracking()
				.OrderBy(s => s.Id)
				.Select(s => s.Id)
				.ToList();

			// Seed CriterionChecks
			if (!context.CriterionChecks.Any())
			{
				var results = Enum.GetValues(typeof(CheckResult)).Cast<CheckResult>().ToArray();

				var checks = Enumerable.Range(0, 20).Select(i => new CriterionCheck
				{
					ScreeningID = screeningIds[i % screeningIds.Count],
					RuleID = (i % 9) + 1,
					Result = results[i % results.Length],
					CheckedDate = DateTime.UtcNow.AddDays(-(i + 1))
				}).ToList();

				context.CriterionChecks.AddRange(checks);
				context.SaveChanges();
			}

			// Seed EligibilityDecisions
			if (!context.EligibilityDecisions.Any())
			{
				var decisions = Enum.GetValues(typeof(EligibilityStatus)).Cast<EligibilityStatus>().ToArray();

				var eligibilityDecisions = Enumerable.Range(0, 20).Select(i => new EligibilityDecision
				{
					ScreeningID = screeningIds[i % screeningIds.Count],
					InvestigatorID = (i % 5) + 1,
					Decision = decisions[i % decisions.Length],
					Reason = i % 2 == 0 ? "Auto-generated reason" : string.Empty,
					DecidedDate = DateTime.UtcNow.AddDays(-(i + 1))
				}).ToList();

				context.EligibilityDecisions.AddRange(eligibilityDecisions);
				context.SaveChanges();
			}
		}
	}
}
