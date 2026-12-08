using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
{
    public void Configure(EntityTypeBuilder<Proposal> entity)
    {
        entity.ToTable("Propuestas", table =>
        {
            table.HasCheckConstraint("CK_Proposals_OfferedPrice", "\"PrecioOfertado\" > 0");
            table.HasCheckConstraint("CK_Proposals_EstimatedArrivalMinutes", "\"MinutosLlegadaEstimados\" BETWEEN 1 AND 10080");
        });
        entity.HasKey(x => x.Id);
        entity.Property(x => x.RequestId).HasColumnName("SolicitudId");
        entity.Property(x => x.TechnicianId).HasColumnName("TecnicoId");
        entity.Property(x => x.OfferedPrice).HasColumnName("PrecioOfertado").HasPrecision(12, 2);
        entity.Property(x => x.Message).HasColumnName("Mensaje").HasMaxLength(1000).IsRequired();
        entity.Property(x => x.EstimatedArrivalMinutes).HasColumnName("MinutosLlegadaEstimados");
        entity.Property(x => x.Status).HasColumnName("Estado").HasConversion<string>().HasMaxLength(24);
        entity.Property(x => x.CreatedAt).HasColumnName("FechaCreacion").HasDefaultValueSql("now()");
        entity.HasIndex(x => new { x.RequestId, x.TechnicianId }).IsUnique();
        entity.HasIndex(x => new { x.RequestId, x.Status });
        entity.HasIndex(x => x.RequestId).IsUnique().HasFilter("\"Estado\" = 'Accepted'");
        entity.HasOne(x => x.Request).WithMany(x => x.Proposals).HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Technician).WithMany().HasForeignKey(x => x.TechnicianId).OnDelete(DeleteBehavior.Restrict);
    }
}
