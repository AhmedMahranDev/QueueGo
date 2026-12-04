using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class QueueSessionConfiguration : IEntityTypeConfiguration<QueueSession>
    {
        public void Configure(EntityTypeBuilder<QueueSession> builder)
        {
            builder.HasKey(session => session.QueueSessionId);

            builder.Property(session => session.SessionDate)
                .IsRequired();

            builder.Property(session => session.StartTime)
                .IsRequired();

            builder.Property(session => session.EndTime)
                .IsRequired(false);

            builder.Property(session => session.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(session => new { session.ServiceId, session.SessionDate });

            builder.HasOne(session => session.Service)
                .WithMany(service => service.QueueSessions)
                .HasForeignKey(session => session.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

