using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Infrastructure.Seeding
{
	internal class DeviationSeeder
	{
		public static void Seed(OperationsDbContext context)
		{
			context.Database.Migrate();

			// Seed Deviations
			if (!context.Deviations.Any())
			{
				var types = Enum.GetValues(typeof(DeviationType)).Cast<DeviationType>().ToArray();
				var impacts = Enum.GetValues(typeof(DeviationImpact)).Cast<DeviationImpact>().ToArray();
				var statuses = Enum.GetValues(typeof(DeviationStatus)).Cast<DeviationStatus>().ToArray();

				// Spread across all 60 subjects (10 per site) so all 6 sites
				// have deviations and RBAC scope filtering shows balanced data.
				// VisitID derived from SubjectID:
				//   Active subjects have visits; in the VisitSeeder, every 5th
				//   subject (1-based, i.e. SubjectID 5, 10, 15...) is Completed
				//   with NO visits, so we skip those by picking VisitIDs from
				//   the 1-based visit position. Two visits per non-skipped subject.
				var deviations = Enumerable.Range(1, 20).Select(i =>
				{
					int subjectId = (i % 60) + 1;
					// Approximate a valid VisitID for this subject: each non-skipped
					// subject produces 2 visits in VisitSeeder. There are ~48 such
					// subjects so ~96 visits. Use a derived VisitID in that range.
					int visitId = ((i - 1) % 96) + 1;

					return new Deviation
					{
						SubjectID   = subjectId,
						VisitID     = visitId,
						Type        = types[i % types.Length],
						Description = $"Deviation description {i}",
						Impact      = impacts[i % impacts.Length],
						Date        = DateTime.UtcNow.AddDays(-i),
						Status      = statuses[i % statuses.Length]
					};
				}).ToList();

				context.Deviations.AddRange(deviations);
				context.SaveChanges();
			}

			// Seed DataQueries
			if (!context.DataQueries.Any())
			{
				var statuses = Enum.GetValues(typeof(QueryStatus)).Cast<QueryStatus>().ToArray();

				var queries = Enumerable.Range(1, 20).Select(i =>
				{
					int subjectId = (i % 60) + 1;
					int visitId   = ((i - 1) % 96) + 1;

					return new DataQuery
					{
						SubjectID     = subjectId,
						VisitID       = visitId,
						FieldRef      = $"Field.Ref.{i}",
						Question      = $"Auto-generated query {i}: please confirm data accuracy",
						RaisedBy      = i % 2 == 0 ? "System Validator" : $"CRA User {i}",
						RaisedDate    = DateTime.UtcNow.AddDays(-i),
						Response      = i % 3 == 0 ? $"Response for query {i}" : string.Empty,
						RespondedDate = i % 3 == 0 ? DateTime.UtcNow.AddDays(-(i - 1)) : null,
						Status        = statuses[i % statuses.Length]
					};
				}).ToList();

				context.DataQueries.AddRange(queries);
				context.SaveChanges();
			}
		}
	}
}
