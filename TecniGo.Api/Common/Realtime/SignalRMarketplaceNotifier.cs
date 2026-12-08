using Microsoft.AspNetCore.SignalR;
using TecniGo.Api.Common.Realtime;

namespace TecniGo.Api.Common.Realtime;

public sealed class SignalRMarketplaceNotifier(IHubContext<TrackingHub> hub) : IMarketplaceNotifier
{
    public Task ProposalSubmittedAsync(Guid clientId, Guid requestId, Guid proposalId, CancellationToken cancellationToken) =>
        hub.Clients.Group(TrackingHub.UserGroup(clientId)).SendAsync("ProposalSubmitted", new { requestId, proposalId }, cancellationToken);

    public async Task ProposalAcceptedAsync(Guid clientId, Guid technicianId, Guid requestId, CancellationToken cancellationToken)
    {
        var payload = new { requestId, status = "Accepted" };
        await Task.WhenAll(
            hub.Clients.Group(TrackingHub.UserGroup(clientId)).SendAsync("ProposalAccepted", payload, cancellationToken),
            hub.Clients.Group(TrackingHub.UserGroup(technicianId)).SendAsync("ProposalAccepted", payload, cancellationToken));
    }
}
