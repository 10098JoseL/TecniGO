using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TecniGo.Api.Common.Exceptions;
using TecniGo.Api.Common.Persistence;
using TecniGo.Api.Common.Realtime;
using TecniGo.Api.Common.Security;
using TecniGo.Api.Common.Storage;
using TecniGo.Api.Domain.Constants;
using TecniGo.Api.Features.Categories;
using TecniGo.Api.Features.Chat;
using TecniGo.Api.Features.ClientDashboard;
using TecniGo.Api.Features.Proposals;
using TecniGo.Api.Features.Requests;
using TecniGo.Api.Features.Auth;
using TecniGo.Api.Features.Reviews;
using TecniGo.Api.Features.Technicians;
using TecniGo.Api.Features.TechnicianDashboard;
using TecniGo.Api.Features.Tracking;

namespace TecniGo.Api.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTecniGoServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TecniGo")
            ?? Environment.GetEnvironmentVariable("TECNIGO_DB");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:TecniGo or the TECNIGO_DB environment variable.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, postgres => postgres.UseNetTopologySuite()));
        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
        services.AddSignalR();
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddHttpContextAccessor();
        services.AddScoped<CurrentUser>();
        services.AddSingleton<PasswordHasher>();
        services.AddSingleton<IFileStorageService, FileStorageService>();

        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>()
            ?? throw new InvalidOperationException("Configure the Jwt section.");
        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer)
            || string.IsNullOrWhiteSpace(jwtOptions.Audience)
            || Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32)
            throw new InvalidOperationException("Configure Jwt:Issuer, Jwt:Audience, and a Jwt:SigningKey of at least 32 bytes.");

        services.AddSingleton(jwtOptions);
        services.AddSingleton<JwtProvider>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = System.Security.Claims.ClaimTypes.Name,
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(token)
                            && (context.HttpContext.Request.Path.StartsWithSegments("/hubs/chat")
                                || context.HttpContext.Request.Path.StartsWithSegments("/hubs/tracking")))
                            context.Token = token;
                        return Task.CompletedTask;
                    }
                };
            });
        services.AddAuthorizationBuilder()
            .AddPolicy(AppRoles.Client, policy => policy.RequireRole(AppRoles.Client))
            .AddPolicy(AppRoles.Technician, policy => policy.RequireRole(AppRoles.Technician));
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.Configure<FormOptions>(options =>
            options.MultipartBodyLengthLimit = 5 * 1024 * 1024 + 64 * 1024);
        services.AddScoped<IMarketplaceNotifier, SignalRMarketplaceNotifier>();
        services.AddAuthFeatures();
        services.AddCategoryFeatures();
        services.AddClientDashboardFeatures();
        services.AddTechnicianDashboardFeatures();
        services.AddTechnicianFeatures();
        services.AddRequestFeatures();
        services.AddProposalFeatures();
        services.AddReviewFeatures();
        services.AddChatFeatures();
        services.AddUpdateLocationFeatures();
        services.AddUpdateServiceStatusFeatures();
        return services;
    }
}
