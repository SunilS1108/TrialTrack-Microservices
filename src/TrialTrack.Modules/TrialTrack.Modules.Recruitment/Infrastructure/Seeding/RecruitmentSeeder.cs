using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Recruitment.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Infrastructure.Seeding
{
	internal class RecruitmentSeeder
	{
		public static void Seed(RecruitmentDbContext context)
		{
			context.Database.Migrate();

			// ── Candidates — 30 rows (10 per study, 3 studies) ───────────────────────
			if (!context.Candidates.Any())
			{
				var referralSources = new[] { "Web", "Clinic", "Partner", "SocialMedia" };
				var statusCycle = new[]
				{
					CandidateStatus.New,
					CandidateStatus.PreScreen,
					CandidateStatus.Screening,
					CandidateStatus.Enrolled,
					CandidateStatus.ScreenFail
				};

				var candidates = new List<Candidate>();
				for (int studyId = 1; studyId <= 3; studyId++)
				{
					for (int i = 1; i <= 10; i++)
					{
						candidates.Add(new Candidate
						{
							StudyID = studyId,
							Name = $"Candidate {studyId}-{i:D3}",
							DOB = DateTime.UtcNow.AddYears(-(25 + (i % 20))),
							Gender = i % 2 == 0 ? "Male" : "Female",
							ContactInfo = $"candidate.{studyId}.{i}@example.com",
							ReferralSource = referralSources[(i - 1) % referralSources.Length],
							ConsentToContact = true,
							Status = statusCycle[(i - 1) % statusCycle.Length]
						});
					}
				}

				context.Candidates.AddRange(candidates);
				context.SaveChanges();
			}

			// ── Campaigns — 6 rows (2 per study) ─────────────────────────────────────
			if (!context.Campaigns.Any())
			{
				var indications = new[] { "Cardiac", "Oncology", "Diabetes" };
				var campaigns = new List<Campaign>();
				for (int studyId = 1; studyId <= 3; studyId++)
				{
					var indication = indications[studyId - 1];
					campaigns.Add(new Campaign
					{
						StudyID    = studyId,
						Name       = $"{indication} Recruitment Drive",
						Channel    = CampaignChannel.Email,
						StartDate  = DateTime.UtcNow.AddDays(-60),
						EndDate    = DateTime.UtcNow.AddDays(30),
						Status     = "Active"
					});
					campaigns.Add(new Campaign
					{
						StudyID    = studyId,
						Name       = $"{indication} Outreach Phase 2",
						Channel    = CampaignChannel.Call,
						StartDate  = DateTime.UtcNow.AddDays(-30),
						EndDate    = DateTime.UtcNow.AddDays(60),
						Status     = "Active"
					});
				}
				context.Campaigns.AddRange(campaigns);
				context.SaveChanges();
			}

			// Load actual candidate IDs (IDENTITY may not start at 1 after retries)
			var candidateIds = context.Candidates
				.AsNoTracking()
				.OrderBy(c => c.Id)
				.Select(c => c.Id)
				.ToList();

			// ── ContactAttempts — 2 per candidate (60 rows for 30 candidates) ────────
			if (!context.ContactAttempts.Any() && candidateIds.Any())
			{
				var attempts = new List<ContactAttempt>();
				foreach (var cid in candidateIds)
				{
					attempts.Add(new ContactAttempt
					{
						CandidateID = cid,
						Channel     = ContactChannel.Call,
						Outcome     = OutreachOutcome.LeftMsg,
						Notes       = "Initial outreach",
						AttemptDate = DateTime.UtcNow.AddDays(-14)
					});
					attempts.Add(new ContactAttempt
					{
						CandidateID = cid,
						Channel     = ContactChannel.Email,
						Outcome     = OutreachOutcome.Connected,
						Notes       = "Follow-up email",
						AttemptDate = DateTime.UtcNow.AddDays(-10)
					});
				}
				context.ContactAttempts.AddRange(attempts);
				context.SaveChanges();
			}

			// ── PreScreens — 1 per candidate whose Status != New ─────────────────────
			if (!context.PreScreens.Any() && candidateIds.Any())
			{
				var candidatesWithStatus = context.Candidates
					.AsNoTracking()
					.OrderBy(c => c.Id)
					.Select(c => new { c.Id, c.Status })
					.ToList();

				var scoreCycle = new[] { 60, 75, 85, 95 };
				var prescreens = new List<PreScreen>();
				int idx = 0;
				foreach (var c in candidatesWithStatus.Where(x => x.Status != CandidateStatus.New))
				{
					int score = scoreCycle[idx % scoreCycle.Length];
					prescreens.Add(new PreScreen
					{
						CandidateID       = c.Id,
						QuestionnaireJSON = "{\"age_check\":\"pass\",\"has_condition\":\"yes\"}",
						Score             = score,
						Result            = score >= 75 ? PreScreenResult.Eligible : PreScreenResult.Review,
						AssessedDate      = DateTime.UtcNow.AddDays(-7)
					});
					idx++;
				}
				context.PreScreens.AddRange(prescreens);
				context.SaveChanges();
			}
		}
	}
}
