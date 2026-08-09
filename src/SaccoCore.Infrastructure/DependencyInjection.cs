using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Application.Guarantors.Services;
using SaccoCore.Infrastructure.Persistence;
using SaccoCore.Infrastructure.Persistence.Interceptors;
using SaccoCore.Infrastructure.Services;

namespace SaccoCore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.Configure<MpesaDarajaOptions>(configuration.GetSection(MpesaDarajaOptions.SectionName));
        services.AddHttpClient<IMpesaService, MpesaDarajaService>();

        services.AddScoped<IGuarantorCapacityService, GuarantorCapacityService>();
        services.AddScoped<ISequenceNumberGenerator, SqlServerSequenceNumberGenerator>();

        services.AddHangfire(cfg => cfg
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));

        services.AddHangfireServer();

        return services;
    }
}
