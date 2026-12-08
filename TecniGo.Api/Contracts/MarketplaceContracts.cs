using TecniGo.Api.Domain.Enums;

namespace TecniGo.Api.Contracts;

public sealed record CreateServiceRequestRequest(
    Guid ClientId, Guid CategoryId, string Title, string Description, string Address,
    double Latitude, double Longitude, DateTimeOffset? ScheduledAt, decimal? EstimatedBudget);

public sealed record CreateServiceRequestResponse(Guid RequestId, RequestStatus Status, DateTimeOffset CreatedAt);

public sealed record NearbyRequestItem(
    Guid RequestId, Guid CategoryId, string CategoryName, string Title, string Description,
    decimal? EstimatedBudget,
    DateTimeOffset? ScheduledAt, double DistanceKm, DateTimeOffset CreatedAt);

public sealed record NearbyRequestsResponse(IReadOnlyList<NearbyRequestItem> Items, int Count);

public sealed record SubmitProposalRequest(Guid TechnicianId, decimal OfferedPrice, string Message, int EstimatedArrivalMinutes);
public sealed record SubmitProposalResponse(Guid ProposalId, Guid RequestId, ProposalStatus Status, DateTimeOffset CreatedAt);
public sealed record AcceptProposalRequest(Guid ClientId);
public sealed record AcceptProposalResponse(Guid RequestId, Guid ProposalId, Guid TechnicianId, RequestStatus Status);

