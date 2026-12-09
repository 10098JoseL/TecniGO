using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("Usuarios");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.FullName).HasColumnName("NombreCompleto").HasMaxLength(160).IsRequired();
        entity.Property(x => x.Email).HasColumnName("Correo").HasMaxLength(320).IsRequired();
        entity.HasIndex(x => x.Email).IsUnique();
        entity.Property(x => x.PasswordHash).HasColumnName("HashContrasena").HasMaxLength(256).IsRequired();
        entity.Property(x => x.Phone).HasColumnName("Telefono").HasMaxLength(32);
        entity.Property(x => x.Role).HasColumnName("Rol").HasConversion<string>().HasMaxLength(24);
        entity.Property(x => x.AvatarUrl).HasColumnName("UrlAvatar").HasMaxLength(2048);
        entity.Property(x => x.CreatedAt).HasColumnName("FechaCreacion").HasDefaultValueSql("now()");
    }
}
