using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
{
    public void Configure(EntityTypeBuilder<ServiceCategory> entity)
    {
        entity.ToTable("CategoriasServicio");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Name).HasColumnName("Nombre").HasMaxLength(120).IsRequired();
        entity.Property(x => x.IconName).HasColumnName("NombreIcono").HasMaxLength(80).IsRequired();
        entity.Property(x => x.Slug).HasColumnName("IdentificadorUrl").HasMaxLength(120).IsRequired();
        entity.HasIndex(x => x.Slug).IsUnique();
        entity.HasData(CategorySeed.All);
    }
}
