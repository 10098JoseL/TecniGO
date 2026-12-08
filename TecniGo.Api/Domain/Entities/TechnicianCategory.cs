namespace TecniGo.Api.Domain.Entities;

public sealed class TechnicianCategory
{
    public Guid TechnicianId { get; set; }
    public Guid CategoryId { get; set; }
    public TechnicianProfile Technician { get; set; } = null!;
    public ServiceCategory Category { get; set; } = null!;
}
