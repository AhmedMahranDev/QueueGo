using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(branch => branch.BranchId);

            builder.Property(branch => branch.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(branch => branch.Address)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(branch => branch.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(branch => new { branch.BusinessId, branch.Name })
                .IsUnique();

            builder.HasOne(branch => branch.Business)
                .WithMany(business => business.Branches)
                .HasForeignKey(branch => branch.BusinessId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

