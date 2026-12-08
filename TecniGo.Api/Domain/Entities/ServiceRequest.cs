using NetTopologySuite.Geometries;
using TecniGo.Api.Domain.Enums;

namespace TecniGo.Api.Domain.Entities;

public sealed class ServiceRequest
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid CategoryId { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Address { get; set; }
    public Point Location { get; set; } = null!;
    public DateTimeOffset? ScheduledAt { get; set; }
    public decimal? EstimatedBudget { get; set; }
    public RequestStatus Status { get; set; }
    public Guid? AssignedTechnicianId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public User Client { get; set; } = null!;
    public ServiceCategory Category { get; set; } = null!;
    public ICollection<RequestPhoto> Photos { get; set; } = new List<RequestPhoto>();
    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
}

