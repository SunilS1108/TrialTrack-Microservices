using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Seeding
{
	internal class ConsentSeeder
	{
		public static void Seed(StudySetupDbContext context)
		{
			context.Database.Migrate();

			// Seed ConsentVersions
			if (!context.ConsentVersions.Any())
			{
				var languages = new[] { "English", "Spanish", "French", "German" };
				var statuses = new[] { "Active", "Expired", "Pending" };

				var versions = Enumerable.Range(1, 20).Select(i => new ConsentVersion
				{
					StudyID = (i % 3) + 1,
					VersionNo = $"{i / 2}.{i % 2}",
					EffectiveFrom = DateTime.UtcNow.AddMonths(-i),
					EffectiveTo = DateTime.UtcNow.AddMonths(i + 6),
					Language = languages[i % languages.Length],
					Status = statuses[i % statuses.Length]
				}).ToList();

				context.ConsentVersions.AddRange(versions);
				context.SaveChanges();
			}

			// Load actual ConsentVersionIDs (identity may not start at 1 after previous failed attempts)
			var consentVersionIds = context.ConsentVersions
				.AsNoTracking()
				.OrderBy(v => v.Id)
				.Select(v => v.Id)
				.ToList();

			// Seed ConsentRecords
			if (!context.ConsentRecords.Any())
			{
				var methods = Enum.GetValues(typeof(ConsentMethod)).Cast<ConsentMethod>().ToArray();
				var signers = Enum.GetValues(typeof(SignerRole)).Cast<SignerRole>().ToArray();
				var statuses = Enum.GetValues(typeof(ConsentStatus)).Cast<ConsentStatus>().ToArray();

				// Pick a CandidateID, derive StudyID so the (Candidate, Study)
				// pair is always valid.
				var records = Enumerable.Range(0, 20).Select(i =>
				{
					int candidateId = (i % 30) + 1;                 // 1..30
					int studyId     = ((candidateId - 1) / 10) + 1; // 1, 2, or 3

					return new ConsentRecord
					{
						CandidateID  = candidateId,
						StudyID      = studyId,
						ConsentVerID = consentVersionIds[i % consentVersionIds.Count],
						Method       = methods[i % methods.Length],
						SignedDate   = DateTime.UtcNow.AddDays(-(i + 1)),
						Signer       = signers[i % signers.Length],
						Status       = statuses[i % statuses.Length]
					};
				}).ToList();

				context.ConsentRecords.AddRange(records);
				context.SaveChanges();
			}
		}
	}
}
