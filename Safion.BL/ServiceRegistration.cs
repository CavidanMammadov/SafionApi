using Microsoft.Extensions.DependencyInjection;
using Safion.BL.Services.Implements;
using Safion.BL.Services.Interfaces;
using Safion.DAL;
using FluentValidation;
using FluentValidation.AspNetCore;
using Safion.BL.ExternalServices.Abstracts;
using Safion.BL.ExternalServices.Implements;
using Safion.BL.Services.Abstracts;
namespace Safion.BL
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenHandler, TokenHandler>();
            services.AddScoped<IAboutCardService, AboutCardService>();
            services.AddScoped<IAdvantageService, AdvantageService>();
            services.AddScoped<IApplicationService, ApplicationService>();
            services.AddScoped<IApplicationInterestedServiceService, ApplicationInterestedServiceService>();
            services.AddScoped<IApproachService, ApproachService>();
            services.AddScoped<ICompanyValueService, CompanyValueService>();
            services.AddScoped<IConditionService, ConditionService>();
            services.AddScoped<IContactInfoService, ContactInfoService>();
            services.AddScoped<IDifficultyService, DifficultyService>();
            services.AddScoped<IEssenceService, EssenceService>();
            services.AddScoped<IEssenceCardService, EssenceCardService>();
            services.AddScoped<ILandingService, LandingService>();
            services.AddScoped<IMissionVisionService, MissionVisionService>();
            services.AddScoped<IPackageService, PackageService>();
            services.AddScoped<IPackageOptionService, PackageOptionService>();
            services.AddScoped<IProblemService, ProblemService>();
            services.AddScoped<IProgramApplymentService, ProgramApplymentService>();
            services.AddScoped<IProgramPurposeService, ProgramPurposeService>();
            services.AddScoped<IResourceService, ResourceService>();
            services.AddScoped<IResultService, ResultService>();
            services.AddScoped<IRiskFactorService, RiskFactorService>();
            services.AddScoped<ISectorService, SectorService>();
            services.AddScoped<ISocialMediaService, SocialMediaService>();
            services.AddScoped<ISolutionService, SolutionService>();
            services.AddScoped<IWhySafionService, WhySafionService>();
            return services;
        }
        public static IServiceCollection AddFluentValidation(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssembly(typeof(ServiceRegistration).Assembly);
            return services;

        }
    }
}
