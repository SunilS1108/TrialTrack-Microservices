using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.Operations.Infrastructure.Seeding
{
	public static class OperationsDatabaseInitializer
	{
		public static void SeedAll(OperationsDbContext context)
		{
			VisitSeeder.Seed(context);
			MedicineSeeder.Seed(context);
			DeviationSeeder.Seed(context);
		}
	}
}
