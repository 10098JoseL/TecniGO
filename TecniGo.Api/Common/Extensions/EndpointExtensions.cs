using TecniGo.Api.Common.Realtime;
using TecniGo.Api.Features.Auth;
using TecniGo.Api.Features.Categories;
using TecniGo.Api.Features.Chat;
using TecniGo.Api.Features.ClientDashboard;
using TecniGo.Api.Features.Proposals;
using TecniGo.Api.Features.Reviews;
using TecniGo.Api.Features.Requests;
using TecniGo.Api.Features.Technicians;
using TecniGo.Api.Features.TechnicianDashboard;
using TecniGo.Api.Features.Tracking;

namespace TecniGo.Api.Common.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapTecniGoEndpoints(this WebApplication app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithName("Health");
        app.MapAuthEndpoints();
        app.MapCategoryEndpoints();
        app.MapClientDashboardEndpoints();
        app.MapTechnicianDashboardEndpoints();
        app.MapRequestEndpoints();
        app.MapProposalEndpoints();
        app.MapTechnicianEndpoints();
        app.MapReviewEndpoints();
        app.MapChatEndpoints();
        app.MapUpdateLocationEndpoints();
        app.MapUpdateServiceStatusEndpoints();
        app.MapHub<TrackingHub>("/hubs/tracking").RequireAuthorization();
        app.MapHub<ChatHub>("/hubs/chat").RequireAuthorization();
        return app;
    }
}
