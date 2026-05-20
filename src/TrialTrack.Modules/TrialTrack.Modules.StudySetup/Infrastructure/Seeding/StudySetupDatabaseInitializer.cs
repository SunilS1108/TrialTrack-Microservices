using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Seeding
{
	public static class StudySetupDatabaseInitializer
	{
		public static void SeedAll(StudySetupDbContext context)
		{
			// Follow Foreign Key order: Study -> Arms/Sites -> Subjects -> Screenings
			StudySeeder.Seed(context);
			RandomizationSeeder.Seed(context);
			ScreeningSeeder.Seed(context);
			ConsentSeeder.Seed(context); // If you have ConsentVersion/Record seeders
		}
	}
}
