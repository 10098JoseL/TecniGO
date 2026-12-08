using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class RequestPhotoConfiguration : IEntityTypeConfiguration<RequestPhoto>
{
    public void Configure(EntityTypeBuilder<RequestPhoto> entity)
    {
        entity.ToTable("FotosSolicitud");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.RequestId).HasColumnName("SolicitudId");
        entity.Property(x => x.ImageUrl).HasColumnName("UrlImagen").HasMaxLength(2048).IsRequired();
        entity.HasOne(x => x.Request).WithMany(x => x.Photos).HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Cascade);
    }
}
