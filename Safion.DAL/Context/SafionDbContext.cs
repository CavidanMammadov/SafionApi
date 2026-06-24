using Microsoft.EntityFrameworkCore;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.DAL.Context
{
    public class SafionDbContext :DbContext
    {
        public SafionDbContext(DbContextOptions options):base(options)
        {
            
        }
        public DbSet<ApplicationInterestedService> ApplicationInterestedServices { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Landing> Landings { get; set; }
        public DbSet<Problem> Problems { get; set; }
        public DbSet<AboutCard> AboutCards { get; set; }
        public DbSet<Advantage> Advantages { get; set; }
        public DbSet<Approach> Approaches { get; set; }
        public DbSet<CompanyValue> CompanyValues { get; set; }
        public DbSet<Condition> Conditions { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Essence> Essences { get; set; }
        public DbSet<EssenceCard> EssenceCards { get; set; }
        public DbSet<MissionVision> MissionVisions { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<PackageOption> PackageOptions { get; set; }
        public DbSet<ProgramApplyment> ProgramApplyments { get; set; }
        public DbSet<ProgramPurpose> ProgramPurposes { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Result> Results { get; set; }
        public DbSet<RiskFactor> RiskFactors { get; set; }
        public DbSet<Sector> Sectors { get; set; }
        public DbSet<SocialMedia> SocialMedias { get; set; }
        public DbSet<Solution> Solutions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<WhySafion> WhySafions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SafionDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
