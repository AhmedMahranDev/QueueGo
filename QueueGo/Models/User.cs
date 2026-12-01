using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Net.Sockets;

namespace QueueGo.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; }


        // Navigation Properties

        public ICollection<UserRole> UserRoles { get; set; }
            = new List<UserRole>();

        public ICollection<BusinessMember> BusinessMemberships { get; set; }
            = new List<BusinessMember>();

        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();

        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();
    }
}
