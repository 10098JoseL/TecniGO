using Microsoft.EntityFrameworkCore;
using Npgsql;
using TecniGo.Api.Common.Persistence;
using TecniGo.Api.Common.Realtime;
using TecniGo.Api.Features.Proposals;
using TecniGo.Api.Features.Requests;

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
        services.AddScoped<IMarketplaceNotifier, SignalRMarketplaceNotifier>();
        services.AddRequestFeatures();
        services.AddProposalFeatures();
        return services;
    }
}
