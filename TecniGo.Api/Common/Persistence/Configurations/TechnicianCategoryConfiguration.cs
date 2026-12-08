using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class TechnicianCategoryConfiguration : IEntityTypeConfiguration<TechnicianCategory>
{
    public void Configure(EntityTypeBuilder<TechnicianCategory> entity)
    {
        entity.ToTable("CategoriasTecnicos");
        entity.Property(x => x.TechnicianId).HasColumnName("TecnicoId");
        entity.Property(x => x.CategoryId).HasColumnName("CategoriaId");
        entity.HasKey(x => new { x.TechnicianId, x.CategoryId });
        entity.HasOne(x => x.Technician).WithMany(x => x.Categories).HasForeignKey(x => x.TechnicianId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Category).WithMany(x => x.Technicians).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
