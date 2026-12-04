using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(user => user.UserId);

            builder.Property(user => user.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(user => user.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(user => user.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(user => user.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(user => user.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(user => user.Email)
                .IsUnique();
        }
    }
}

