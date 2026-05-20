using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.Identity.Infrastructure.Seeding
{
    public static class IdentityDatabaseInitializer
    {
        public static void SeedAll(IdentityDbContext context)
        {
            // The order matters: Users first, then UserStudySite assignments
            IdentitySeeder.Seed(context);
            UserStudySiteSeeder.Seed(context);
        }
    }
}
