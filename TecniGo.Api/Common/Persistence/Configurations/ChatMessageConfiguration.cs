using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> entity)
    {
        entity.ToTable("MensajesChat");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.RequestId).HasColumnName("SolicitudId");
        entity.Property(x => x.SenderId).HasColumnName("RemitenteId");
        entity.Property(x => x.Text).HasColumnName("Texto").HasMaxLength(2000).IsRequired();
        entity.Property(x => x.CreatedAt).HasColumnName("FechaCreacion").HasDefaultValueSql("now()");
        entity.HasIndex(x => new { x.RequestId, x.CreatedAt });
        entity.HasOne(x => x.Request).WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Sender).WithMany().HasForeignKey(x => x.SenderId).OnDelete(DeleteBehavior.Restrict);
    }
}