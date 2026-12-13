using TaskManagementSystem.Domain.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserName)
            .HasColumnType("citext")
            .IsRequired()
            .HasMaxLength(UserConstraints.UserNameMaxLength);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(UserConstraints.FirstNameMaxLength);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(UserConstraints.LastNameMaxLength);

        builder.Property(x => x.Email)
            .HasColumnType("citext")
            .IsRequired()
            .HasMaxLength(UserConstraints.EmailMaxLength);

        builder.Property(x => x.PasswordHash)
            .IsRequired()
            .HasMaxLength(UserConstraints.PasswordHashMaxLength);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(UserConstraints.PhoneNumberMaxLength);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(x => x.UserName)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasOne(x => x.Role)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.RefreshTokens)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Comments)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}