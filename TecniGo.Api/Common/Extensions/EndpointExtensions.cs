using TecniGo.Api.Common.Realtime;
using TecniGo.Api.Features.Proposals;
using TecniGo.Api.Features.Requests;

namespace TecniGo.Api.Common.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapTecniGoEndpoints(this WebApplication app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithName("Health");
        app.MapRequestEndpoints();
        app.MapProposalEndpoints();
        app.MapHub<TrackingHub>("/hubs/tracking");
        return app;
    }
}
