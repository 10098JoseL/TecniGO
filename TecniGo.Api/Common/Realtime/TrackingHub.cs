using Microsoft.AspNetCore.SignalR;

namespace TecniGo.Api.Common.Realtime;

public sealed class TrackingHub : Hub
{
    public static string UserGroup(Guid userId) => $"user:{userId:D}";

    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier;
        if (Guid.TryParse(userId, out var parsed))
            await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(parsed));

        await base.OnConnectedAsync();
    }
}
