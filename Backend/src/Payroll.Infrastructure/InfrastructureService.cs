using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Payroll.Application.Constants;
using Payroll.Application.Contracts;
using Payroll.Dtos.Common;
using Payroll.Domain.Entities;
using Payroll.Infrastructure.Managers;
using Payroll.Infrastructure.Seeding;

namespace Payroll.Infrastructure
{
    public static class InfrastructureService
    {
        private const string ConnectionStringName = "Payroll";

        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

            services.AddDbContext<PayrollDbContext>(options => options.UseNpgsql(connectionString));

            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 6;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<PayrollDbContext>();

            services.AddOptions<JwtSettings>()
                .Bind(configuration.GetSection(JwtSettings.SectionName))
                .Validate(settings => settings.IsValid(), $"The '{JwtSettings.SectionName}' settings are incomplete. The signing key needs at least {JwtSettings.SigningKeyMinLength} characters.")
                .ValidateOnStart();

            services.AddOptions<PayrollSettings>()
                .Bind(configuration.GetSection(PayrollSettings.SectionName))
                .Validate(settings => settings.IsValid(), $"The '{PayrollSettings.SectionName}' settings are not valid. Tax brackets must be in ascending order with no limit on the last one, rates must be between 0 and 1, and the insurance cap must be above 0.")
                .ValidateOnStart();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtSettings>>((options, jwtSettings) =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = jwtSettings.Value.Issuer,
                        ValidAudience = jwtSettings.Value.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Value.SigningKey)),
                        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                        NameClaimType = ClaimNames.Email,
                        RoleClaimType = ClaimNames.Role,
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
                });

            // Every endpoint needs a login unless it is marked [AllowAnonymous].
            services.AddAuthorizationBuilder()
                .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
                .AddPolicy(RoleNames.Hr, policy => policy.RequireRole(RoleNames.Hr));

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddSingleton<IAccessTokenGenerator, JwtAccessTokenGenerator>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

            services.Configure<SeedDataOptions>(configuration.GetSection(SeedDataOptions.SectionName));
            services.AddScoped<DatabaseInitializer>();

            return services;
        }

        public static async Task InitializeDatabaseAsync(this IServiceProvider services)
        {
            await using AsyncServiceScope scope = services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync();
        }
    }
}
