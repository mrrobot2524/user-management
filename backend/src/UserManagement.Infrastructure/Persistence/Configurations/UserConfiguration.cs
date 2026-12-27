using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Domain.Users;

namespace UserManagement.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public const string UniqueEmailIndex = "ux_users_email";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).ValueGeneratedNever();

        builder.Property(user => user.Name).HasMaxLength(100);
        builder.Property(user => user.Email).HasColumnType("citext");
        builder.Property(user => user.EmailConfirmationTokenHash).HasMaxLength(64);
        builder.Ignore(user => user.Status);

        builder.HasIndex(user => user.Email)
            .IsUnique()
            .HasDatabaseName(UniqueEmailIndex);

        builder.HasIndex(user => user.EmailConfirmationTokenHash)
            .IsUnique();
    }
}