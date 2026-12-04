using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class BusinessConfiguration : IEntityTypeConfiguration<Business>
    {
        public void Configure(EntityTypeBuilder<Business> builder)
        {
            builder.HasKey(business => business.BusinessId);

            builder.Property(business => business.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(business => business.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(business => business.BusinessType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(business => business.ApprovalStatus)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(business => business.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}

