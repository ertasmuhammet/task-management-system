using TaskManagementSystem.Domain.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TokenHash)
            .IsRequired()
            .HasMaxLength(RefreshTokenConstraints.TokenHashMaxLength);

        builder.Property(x => x.Expires)
            .IsRequired();

        builder.Property(x => x.IsRevoked)
            .HasDefaultValue(false);

        // PostgreSQL'in her satırda otomatik tuttuğu "xmin" sistem kolonu,
        // eşzamanlılık kontrolü (optimistic concurrency) için kullanılır.
        // Aynı token iki istekte aynı anda kullanılırsa ikinci kayıt reddedilir.
        builder.Property<uint>("Version")
            .IsRowVersion();

        builder.HasOne(x => x.User)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.TokenHash)
            .IsUnique();
    }
}
