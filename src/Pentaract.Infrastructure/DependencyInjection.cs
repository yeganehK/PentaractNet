using System.Net;
using System.Net.Security;
using System.Security.Authentication;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Pentaract.Domain.Interfaces;
using Pentaract.Infrastructure.Auth;
using Pentaract.Infrastructure.BackgroundServices;
using Pentaract.Infrastructure.Persistence;
using Pentaract.Infrastructure.Persistence.Repositories;
using Pentaract.Infrastructure.Telegram;

namespace Pentaract.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<PentaractDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IApiTokenRepository, ApiTokenRepository>();
        services.AddScoped<IStorageRepository, StorageRepository>();
        services.AddScoped<IStorageAccessRepository, StorageAccessRepository>();
        services.AddScoped<IStorageWorkerRepository, StorageWorkerRepository>();
        services.AddScoped<IStorageFileRepository, StorageFileRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PentaractDbContext>());

        // Auth
        services.AddScoped<IJwtService, JwtService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<DatabaseSeeder>();

        // Telegram
        services.AddHttpClient<ITelegramBotApiClient, TelegramBotApiClient>(client =>
            {
                client.BaseAddress = new Uri("https://tapi.bale.ai");
                client.DefaultRequestVersion = HttpVersion.Version11;
                client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
                client.Timeout = TimeSpan.FromSeconds(30);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                SslOptions = new SslClientAuthenticationOptions
                {
                    EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
                }
            });
        services.AddSingleton<StorageWorkerScheduler>();

        // Background services
        services.AddSingleton<IStorageManagerChannel, StorageManagerChannel>();
        services.AddHostedService<StorageManagerHostedService>();

        // Authentication
        var jwtSecret = configuration["Jwt:Secret"] ?? "super-secret-key-change-in-production-min-32-chars!!";
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "MultiAuth";
            options.DefaultChallengeScheme = "MultiAuth";
        })
        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"] ?? "pentaract",
                ValidAudience = configuration["Jwt:Audience"] ?? "pentaract",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
            };
        })
        .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
            ApiKeyAuthenticationOptions.Scheme, _ => { })
        .AddPolicyScheme("MultiAuth", "JWT or API Key", options =>
        {
            options.ForwardDefaultSelector = context =>
            {
                if (context.Request.Headers.ContainsKey(ApiKeyAuthenticationOptions.HeaderName))
                    return ApiKeyAuthenticationOptions.Scheme;
                return JwtBearerDefaults.AuthenticationScheme;
            };
        });

        services.AddAuthorization();

        return services;
    }
}
