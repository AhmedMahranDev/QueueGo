using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(role => role.RoleId);

            builder.Property(role => role.RoleName)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(role => role.RoleName)
                .IsUnique();
        }
    }
}

