using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> entity)
    {
        entity.ToTable("SolicitudesServicio", table =>
            table.HasCheckConstraint("CK_ServiceRequests_EstimatedBudget", "\"PresupuestoEstimado\" IS NULL OR \"PresupuestoEstimado\" > 0"));
        entity.HasKey(x => x.Id);
        entity.Property(x => x.ClientId).HasColumnName("ClienteId");
        entity.Property(x => x.CategoryId).HasColumnName("CategoriaId");
        entity.Property(x => x.Title).HasColumnName("Titulo").HasMaxLength(120).IsRequired();
        entity.Property(x => x.Description).HasColumnName("Descripcion").HasMaxLength(4000).IsRequired();
        entity.Property(x => x.Address).HasColumnName("Direccion").HasMaxLength(300).IsRequired();
        entity.Property(x => x.Location).HasColumnName("Ubicacion").HasColumnType("geography(Point,4326)").IsRequired();
        entity.Property(x => x.ScheduledAt).HasColumnName("FechaProgramada");
        entity.Property(x => x.EstimatedBudget).HasColumnName("PresupuestoEstimado").HasPrecision(12, 2);
        entity.Property(x => x.Status).HasColumnName("Estado").HasConversion<string>().HasMaxLength(24);
        entity.Property(x => x.AssignedTechnicianId).HasColumnName("TecnicoAsignadoId");
        entity.Property(x => x.CreatedAt).HasColumnName("FechaCreacion").HasDefaultValueSql("now()");
        entity.HasIndex(x => x.Location).HasMethod("gist");
        entity.HasIndex(x => new { x.Status, x.CreatedAt });
        entity.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<TechnicianProfile>().WithMany().HasForeignKey(x => x.AssignedTechnicianId).OnDelete(DeleteBehavior.Restrict);
    }
}
