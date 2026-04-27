using ProjectName.Domain.Interfaces;
using ProjectName.Domain.Settings;
using ProjectName.Persistence;
using ProjectName.Persistence.DomainEvents;

namespace ProjectName.Api.Configuration;

internal static class ServiceCollectionExtension
{
    public static void AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks();
        /*
           .AddCheck("CredoBnkDB-check", new SqlConnectionHealthCheck(configuration.GetConnectionString("CredoBnk")), HealthStatus.Unhealthy, new string[] { "CredoBnk", "Database" })
           .AddUrlGroup(new Uri(configuration.GetSection("ExternalServiceSettings")["PTBridgeUrl"]), name: "PTBridgeService-check", tags: new string[] { "PTBridge", "Service" });
        */
    }

    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ITodoQueryRepository, TodoQueryRepository>();
        services.AddScoped<ITodoCommandRepository, TodoCommandRepository>();
    }

    public static void AddServices(this IServiceCollection services)
    {
        // Method intentionally left empty.
    }

    public static void AddSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ConnectionStrings>(configuration.GetSection("ConnectionStrings"));
    }
}
