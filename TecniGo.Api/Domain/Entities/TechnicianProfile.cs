using NetTopologySuite.Geometries;

namespace TecniGo.Api.Domain.Entities;

public sealed class TechnicianProfile
{
    public Guid UserId { get; set; }
    public required string Bio { get; set; }
    public int YearsExperience { get; set; }
    public bool IsAvailable { get; set; }
    public double CoverageRadiusKm { get; set; }
    public Point? CurrentLocation { get; set; }
    public DateTimeOffset? CurrentLocationUpdatedAt { get; set; }
    public decimal AverageRating { get; set; }
    public int CompletedJobsCount { get; set; }
    public User User { get; set; } = null!;
    public ICollection<TechnicianCategory> Categories { get; set; } = new List<TechnicianCategory>();
}
