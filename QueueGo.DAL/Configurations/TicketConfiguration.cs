using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Configurations
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasKey(ticket => ticket.TicketId);

            builder.Property(ticket => ticket.TicketNumber)
                .IsRequired();

            builder.Property(ticket => ticket.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(ticket => ticket.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(ticket => new { ticket.QueueSessionId, ticket.TicketNumber })
                .IsUnique();

            builder.HasIndex(ticket => new { ticket.QueueSessionId, ticket.UserId })
                .IsUnique()
                .HasFilter("[Status] NOT IN ('Completed', 'Cancelled')");

            builder.HasOne(ticket => ticket.QueueSession)
                .WithMany(session => session.Tickets)
                .HasForeignKey(ticket => ticket.QueueSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ticket => ticket.User)
                .WithMany(user => user.Tickets)
                .HasForeignKey(ticket => ticket.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

