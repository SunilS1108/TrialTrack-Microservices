using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.Monitoring.Infrastructure.Seeding
{
	public static class MonitoringDatabaseInitializer
	{
		public static void SeedAll(MonitoringDbContext context)
		{
			TrialReportSeeder.Seed(context);
			PROSeeder.Seed(context);
			NotificationSeeder.Seed(context);
		}
	}
}
