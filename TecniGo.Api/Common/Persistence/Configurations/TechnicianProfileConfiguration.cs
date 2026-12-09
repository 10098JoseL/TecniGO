using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class TechnicianProfileConfiguration : IEntityTypeConfiguration<TechnicianProfile>
{
    public void Configure(EntityTypeBuilder<TechnicianProfile> entity)
    {
        entity.ToTable("PerfilesTecnicos", table =>
        {
            table.HasCheckConstraint("CK_TechnicianProfiles_YearsExperience", "\"AniosExperiencia\" >= 0");
            table.HasCheckConstraint("CK_TechnicianProfiles_CoverageRadiusKm", "\"RadioCoberturaKm\" > 0 AND \"RadioCoberturaKm\" <= 500");
            table.HasCheckConstraint("CK_TechnicianProfiles_AverageRating", "\"CalificacionPromedio\" BETWEEN 0 AND 5");
        });
        entity.HasKey(x => x.UserId);
        entity.Property(x => x.UserId).HasColumnName("UsuarioId");
        entity.Property(x => x.Bio).HasColumnName("Biografia").HasMaxLength(2000).IsRequired();
        entity.Property(x => x.YearsExperience).HasColumnName("AniosExperiencia");
        entity.Property(x => x.IsAvailable).HasColumnName("EstaDisponible");
        entity.Property(x => x.CoverageRadiusKm).HasColumnName("RadioCoberturaKm").HasPrecision(7, 2);
        entity.Property(x => x.CurrentLocation).HasColumnName("UbicacionActual").HasColumnType("geography(Point,4326)");
        entity.Property(x => x.CurrentLocationUpdatedAt).HasColumnName("FechaActualizacionUbicacion");
        entity.Property(x => x.AverageRating).HasColumnName("CalificacionPromedio").HasPrecision(3, 2);
        entity.Property(x => x.CompletedJobsCount).HasColumnName("TrabajosCompletados");
        entity.HasIndex(x => x.CurrentLocation).HasMethod("gist");
        entity.HasOne(x => x.User).WithOne(x => x.TechnicianProfile).HasForeignKey<TechnicianProfile>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
