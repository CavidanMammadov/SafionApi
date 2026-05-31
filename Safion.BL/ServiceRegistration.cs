using Microsoft.Extensions.DependencyInjection;
using Safion.BL.Services.Implements;
using Safion.BL.Services.Interfaces;
using Safion.DAL;
using FluentValidation;
using FluentValidation.AspNetCore;
using Safion.BL.ExternalServices.Abstracts;
using Safion.BL.ExternalServices.Implements;
namespace Safion.BL
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenHandler, TokenHandler>();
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