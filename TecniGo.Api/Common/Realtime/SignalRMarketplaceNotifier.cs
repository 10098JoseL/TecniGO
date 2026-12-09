using Microsoft.AspNetCore.SignalR;
using TecniGo.Api.Domain.Enums;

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

    public Task RequestCancelledAsync(Guid clientId, IReadOnlyCollection<Guid> technicianIds, Guid requestId, CancellationToken cancellationToken)
    {
        var payload = new { requestId, status = "Cancelled" };
        var recipients = technicianIds
            .Append(clientId)
            .Distinct()
            .Select(id => hub.Clients.Group(TrackingHub.UserGroup(id)).SendAsync("RequestCancelled", payload, cancellationToken));
        return Task.WhenAll(recipients);
    }

    public Task ServiceLocationUpdatedAsync(Guid requestId, double latitude, double longitude, DateTimeOffset updatedAt, CancellationToken cancellationToken) =>
        hub.Clients.Group(TrackingHub.RequestGroup(requestId))
            .SendAsync("ServiceLocationUpdated", new { requestId, latitude, longitude, updatedAt }, cancellationToken);

    public async Task ServiceStatusUpdatedAsync(Guid clientId, Guid technicianId, Guid requestId, RequestStatus status, CancellationToken cancellationToken)
    {
        var payload = new { requestId, status };
        await Task.WhenAll(
            hub.Clients.Group(TrackingHub.UserGroup(clientId)).SendAsync("ServiceStatusUpdated", payload, cancellationToken),
            hub.Clients.Group(TrackingHub.UserGroup(technicianId)).SendAsync("ServiceStatusUpdated", payload, cancellationToken),
            hub.Clients.Group(TrackingHub.RequestGroup(requestId)).SendAsync("ServiceStatusUpdated", payload, cancellationToken));
    }

    public Task ChatMessageSentAsync(Guid requestId, Guid messageId, Guid senderId, string text, DateTimeOffset createdAt, CancellationToken cancellationToken) =>
        hub.Clients.Group(TrackingHub.RequestGroup(requestId))
            .SendAsync("ChatMessageReceived", new { requestId, messageId, senderId, text, createdAt }, cancellationToken);
}
