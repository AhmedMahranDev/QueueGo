using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Data
{
    public class QueueGoDbContext : DbContext
    {

          public QueueGoDbContext(DbContextOptions<QueueGoDbContext> options)
                : base(options)
            {
            }

            public DbSet<User> Users { get; set; }
            public DbSet<Role> Roles { get; set; }
            public DbSet<UserRole> UserRoles { get; set; }
            public DbSet<Business> Businesses { get; set; }
            public DbSet<BusinessMember> BusinessMembers { get; set; }
            public DbSet<Branch> Branches { get; set; }
            public DbSet<Service> Services { get; set; }
            public DbSet<QueueSession> QueueSessions { get; set; }
            public DbSet<Ticket> Tickets { get; set; }
            public DbSet<Review> Reviews { get; set; }




            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.ApplyConfigurationsFromAssembly(
                    typeof(QueueGoDbContext).Assembly
                );
            }
        }
}
