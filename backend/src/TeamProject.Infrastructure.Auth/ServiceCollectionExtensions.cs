using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TeamProject.Core.Domain.Auth;
using TeamProject.Infrastructure.Auth.RegularUsers;
using TeamProject.Infrastructure.Auth.SystemUsers;

namespace TeamProject.Infrastructure.Auth
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Настроить аутентификацию и авторизацию приложения
        /// </summary>
        /// <remarks>
        /// Будет использоваться:
        /// <list type="table">
        /// <item><term>JWT Bearer</term><description>для людей</description></item>
        /// <item><term>Basic</term><description>для интеграций</description></item>
        /// </list>
        /// </remarks>
        public static IServiceCollection ConfigureAppAuth(this IServiceCollection services, string jwtIssuer)
        {
            services.AddScoped<AuthenticatedUser>();
            services.AddScoped<IAuthenticatedUser>(sp => sp.GetRequiredService<AuthenticatedUser>());
            services.AddScoped<IAuthenticatedUserInitializer>(sp => sp.GetRequiredService<AuthenticatedUser>());

            services.AddScoped<SystemUser>();
            services.AddScoped<ISystemUser>(sp => sp.GetRequiredService<SystemUser>());
            services.AddScoped<ISystemUserInitializer>(sp => sp.GetRequiredService<SystemUser>());

            services.AddScoped<IAuthorizationHandler, AuthenticatedUserHandler>();
            services.AddScoped<IAuthorizationHandler, SystemUserHandler>();

            services
                .AddAuthentication(authentication =>
                {
                    authentication.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    authentication.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.Authority = jwtIssuer;
                    options.RequireHttpsMetadata = true;
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtIssuer,
                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        ValidateIssuerSigningKey = true,
                        ValidateAudience = false,
                    };
                });

            services
                .AddAuthentication(BasicAuthentication.AuthenticationScheme‌​)
                .AddScheme<AuthenticationSchemeOptions, BasicAuthentication.Handler>(BasicAuthentication.AuthenticationScheme‌​, options => { });

            var regularUserPolicy = new AuthorizationPolicyBuilder()
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme‌​)
                .RequireAuthenticatedUser()
                .AddRequirements(new AuthenticatedUserRequirement())
                .Build();

            var systemUserPolicy = new AuthorizationPolicyBuilder()
                .AddAuthenticationSchemes(BasicAuthentication.AuthenticationScheme‌​)
                .RequireAuthenticatedUser()
                .AddRequirements(new SystemUserRequirement())
                .Build();

            services
                .AddAuthorizationBuilder()
                .SetDefaultPolicy(regularUserPolicy)
                .SetFallbackPolicy(regularUserPolicy)
                .AddPolicy(AuthorizationPolicyName.Integrations, systemUserPolicy);

            return services;
        }
    }
}
