using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(review => review.ReviewId);

            builder.Property(review => review.Rating)
                .IsRequired();

            builder.ToTable(table => table.HasCheckConstraint(
                "CK_Reviews_Rating_Range",
                "[Rating] BETWEEN 1 AND 5"));

            builder.Property(review => review.Comment)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(review => review.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(review => new { review.UserId, review.BusinessId })
                .IsUnique();

            builder.HasOne(review => review.User)
                .WithMany(user => user.Reviews)
                .HasForeignKey(review => review.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(review => review.Business)
                .WithMany(business => business.Reviews)
                .HasForeignKey(review => review.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

