using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TecniGo.Api.Common.Persistence;
using TecniGo.Api.Domain.Enums;

namespace TecniGo.Api.Common.Realtime;

public sealed class ChatHub(AppDbContext db) : Hub
{
    public async Task JoinRequest(Guid requestId)
    {
        if (!Guid.TryParse(Context.User?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            throw new HubException("An authenticated account is required.");

        var isParticipant = await db.ServiceRequests.AsNoTracking()
            .AnyAsync(x => x.Id == requestId
                && (x.ClientId == userId || x.AssignedTechnicianId == userId)
                && x.Status != RequestStatus.Cancelled, Context.ConnectionAborted);
        if (!isParticipant)
            throw new HubException("The request is not available to this account.");

        await Groups.AddToGroupAsync(Context.ConnectionId, TrackingHub.RequestGroup(requestId), Context.ConnectionAborted);
    }
}