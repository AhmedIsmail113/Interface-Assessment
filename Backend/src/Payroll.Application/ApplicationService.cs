using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Payroll.Application.Pipelines;
using Payroll.Application.Services;

namespace Payroll.Application
{
    public static class ApplicationService
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            Assembly assembly = typeof(ApplicationService).Assembly;

            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(assembly);
                configuration.AddOpenBehavior(typeof(ValidationPipelineBehavior<,>));
            });
            services.AddValidatorsFromAssembly(assembly);

            services.AddSingleton(TimeProvider.System);
            services.AddScoped<AuthTokenIssuer>();
            services.AddScoped<PayrollCalculator>();

            return services;
        }
    }
}
