using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.HasKey(service => service.ServiceId);

            builder.Property(service => service.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(service => service.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(service => service.AverageDuration)
                .IsRequired();

            builder.Property(service => service.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasIndex(service => new { service.BranchId, service.Name })
                .IsUnique();

            builder.HasOne(service => service.Branch)
                .WithMany(branch => branch.Services)
                .HasForeignKey(service => service.BranchId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

