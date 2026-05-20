using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Monitoring.Domain.Entities;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Seeding
{
	internal class TrialReportSeeder
	{
		public static void Seed(MonitoringDbContext context)
		{
			context.Database.Migrate();

			if (!context.TrialReports.Any())
			{
				// Define some sample scopes
				var scopes = new[]
				{
					"Study-Level",
					"Site-Level",
					"Safety",
					"Recruitment",
					"Adherence",
					"Data Quality"
				};

				var reports = Enumerable.Range(1, 20).Select(i => new TrialReport
				{
					Scope = scopes[i % scopes.Length],
					GeneratedDate = DateTime.UtcNow.AddDays(-i).AddHours(i),
					MetricsJSON = (i % 4) switch
					{
						0 => $"{{'enrollment_rate': {0.7 + (i % 3) * 0.05}}}",
						1 => $"{{'site_id': {i % 5 + 1}, 'adherence': {0.9 + (i % 2) * 0.05}}}",
						2 => $"{{'ae_count': {10 + i}}}",
						_ => $"{{'funnel': '{25 - i}-{10 - (i % 5)}-{5 - (i % 3)}'}}"
					}
				}).ToList();

				context.TrialReports.AddRange(reports);
				context.SaveChanges();
			}
		}
	}
}
