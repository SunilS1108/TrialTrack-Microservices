using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TrialTrack.Modules.Recruitment.Infrastructure
{
    public class RecruitmentDbContextFactory : IDesignTimeDbContextFactory<RecruitmentDbContext>
    {
        public RecruitmentDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<RecruitmentDbContext>()
                .UseSqlServer("Server=LTIN719743\\SQLEXPRESS;Database=TrialTrackDb;Trusted_Connection=True;TrustServerCertificate=True;")
                .Options;

            return new RecruitmentDbContext(options);
        }
    }
}
