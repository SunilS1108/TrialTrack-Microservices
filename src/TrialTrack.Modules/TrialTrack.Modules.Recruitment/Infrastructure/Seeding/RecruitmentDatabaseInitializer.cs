using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.Recruitment.Infrastructure.Seeding
{
	public static class RecruitmentDatabaseInitializer
	{
		public static void SeedAll(RecruitmentDbContext context)
		{
			RecruitmentSeeder.Seed(context);
		}
	}
}
