using Microsoft.Extensions.DependencyInjection;
using Safion.Core.Repositories;
using Safion.DAL.Repositories;

namespace Safion.DAL
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IApplicationInterestedServiceRepository, ApplicationInterestedServiceRepository>();
            services.AddScoped<IApplicationRepository, ApplicationRepository>();
            services.AddScoped<ILandingRepository, LandingRepository>();
            services.AddScoped<IProblemRepository, ProblemRepository>();
            services.AddScoped<IAboutCardRepository, AboutCardRepository>();
            services.AddScoped<IAdvantageRepository, AdvantageRepository>();
            services.AddScoped<IApproachRepository, ApproachRepository>();
            services.AddScoped<ICompanyValueRepository, CompanyValueRepository>();
            services.AddScoped<IConditionRepository, ConditionRepository>();
            services.AddScoped<IContactInfoRepository, ContactInfoRepository>();
            services.AddScoped<IDifficultRepository, DifficultyRepository>();
            services.AddScoped<IEssenceRepository, EssenceRepository>();
            services.AddScoped<IEssenceCardRepository, EssenceCardRepository>();
            services.AddScoped<IMissionVisionRepository, MissionVisionRepository>();
            services.AddScoped<IPackageRepository, PackageRepository>();
            services.AddScoped<IPackageOptionRepository, PackageOptionRepository>();
            services.AddScoped<IProgramApplymentRepository, ProgramApplymentRepository>();
            services.AddScoped<IProgramPurposeRepository, ProgramPurposeRepository>();
            services.AddScoped<IResourceRepository, ResourceRepository>();
            services.AddScoped<IResultRepository, ResultRepository>();
            services.AddScoped<IRiskFactorRepository, RiskFactorRepository>();
            services.AddScoped<ISectorRepository, SectorRepository>();
            services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
            services.AddScoped<ISolutionRepository, SolutionRepository>();
            services.AddScoped<IWhySafionRepository, WhySafionRepository>();
            return services;
        }
    }
}
