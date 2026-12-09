using TecniGo.Api.Domain.Enums;

namespace TecniGo.Api.Domain.Entities;

public sealed class User
{
    public Guid Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public string? Phone { get; set; }
    public UserRole Role { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public TechnicianProfile? TechnicianProfile { get; set; }
}

