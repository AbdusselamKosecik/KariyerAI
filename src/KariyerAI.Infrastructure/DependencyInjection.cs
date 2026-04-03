using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using KariyerAI.Infrastructure.AI;
using KariyerAI.Infrastructure.BackgroundJobs;
using KariyerAI.Infrastructure.Caching;
using KariyerAI.Infrastructure.Auth;
using KariyerAI.Infrastructure.Persistence;
using KariyerAI.Infrastructure.Search;
using KariyerAI.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using StackExchange.Redis;

namespace KariyerAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // PostgreSQL
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        });
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        // Dragonfly (Redis-compatible)
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));
        services.AddScoped<ICacheService, RedisCacheService>();

        // Elasticsearch
        services.AddSingleton<ElasticsearchClient>(_ =>
        {
            var url = configuration["Elasticsearch:Url"]!;
            var settings = new ElasticsearchClientSettings(new Uri(url));
            return new ElasticsearchClient(settings);
        });
        services.AddScoped<ISearchService, ElasticsearchService>();

        // Cerebras AI
        services.Configure<CerebrasOptions>(configuration.GetSection("Cerebras"));
        services.AddHttpClient<IAiService, CerebrasService>();

        // MinIO Storage
        services.Configure<MinioOptions>(configuration.GetSection("MinIO"));
        services.AddScoped<IFileStorageService, MinioStorageService>();

        // Background Jobs
        services.AddHostedService<ExpiredListingJob>();

        // Auth
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        // Current User
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        // OpenTelemetry + Jaeger
        var jaegerEndpoint = configuration["Jaeger:Endpoint"] ?? "http://localhost:4317";
        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService("KariyerAI.API", serviceVersion: "1.0.0"))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation(opts =>
                {
                    opts.Filter = ctx => !ctx.Request.Path.StartsWithSegments("/swagger");
                })
                .AddHttpClientInstrumentation()
                .AddEntityFrameworkCoreInstrumentation()
                .AddNpgsql()
                .AddRedisInstrumentation()
                .AddSource("KariyerAI.*")
                .AddOtlpExporter(opts =>
                {
                    opts.Endpoint = new Uri(jaegerEndpoint);
                    opts.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                }))
            .WithMetrics(metrics => metrics
                .AddMeter("Microsoft.AspNetCore.Hosting")
                .AddMeter("Microsoft.AspNetCore.Server.Kestrel")
                .AddMeter("System.Net.Http"));

        return services;
    }
}
