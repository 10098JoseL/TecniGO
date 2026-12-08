using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> entity)
    {
        entity.ToTable("Resenas", table =>
        {
            table.HasCheckConstraint("CK_Reviews_Rating", "\"Calificacion\" BETWEEN 1 AND 5");
            table.HasCheckConstraint("CK_Reviews_PunctualityScore", "\"Puntualidad\" BETWEEN 1 AND 5");
            table.HasCheckConstraint("CK_Reviews_QualityScore", "\"Calidad\" BETWEEN 1 AND 5");
        });
        entity.HasKey(x => x.Id);
        entity.Property(x => x.RequestId).HasColumnName("SolicitudId");
        entity.Property(x => x.ClientId).HasColumnName("ClienteId");
        entity.Property(x => x.TechnicianId).HasColumnName("TecnicoId");
        entity.Property(x => x.Rating).HasColumnName("Calificacion");
        entity.Property(x => x.PunctualityScore).HasColumnName("Puntualidad");
        entity.Property(x => x.QualityScore).HasColumnName("Calidad");
        entity.Property(x => x.Comment).HasColumnName("Comentario").HasMaxLength(2000);
        entity.Property(x => x.CreatedAt).HasColumnName("FechaCreacion").HasDefaultValueSql("now()");
        entity.HasIndex(x => x.RequestId).IsUnique();
        entity.HasOne<ServiceRequest>().WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<User>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<TechnicianProfile>().WithMany().HasForeignKey(x => x.TechnicianId).OnDelete(DeleteBehavior.Restrict);
    }
}
