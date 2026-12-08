namespace TecniGo.Api.Common.Realtime;

public interface IMarketplaceNotifier
{
    Task ProposalSubmittedAsync(Guid clientId, Guid requestId, Guid proposalId, CancellationToken cancellationToken);
    Task ProposalAcceptedAsync(Guid clientId, Guid technicianId, Guid requestId, CancellationToken cancellationToken);
}
