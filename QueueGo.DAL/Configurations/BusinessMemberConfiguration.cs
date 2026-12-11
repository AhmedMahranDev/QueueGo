using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class BusinessMemberConfiguration : IEntityTypeConfiguration<BusinessMember>
    {
        public void Configure(EntityTypeBuilder<BusinessMember> builder)
        {
            builder.HasKey(member => new { member.BusinessId, member.UserId });

            builder.HasOne(member => member.Business)
                .WithMany(business => business.BusinessMembers)
                .HasForeignKey(member => member.BusinessId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(member => member.User)
                .WithMany(user => user.BusinessMemberships)
                .HasForeignKey(member => member.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

