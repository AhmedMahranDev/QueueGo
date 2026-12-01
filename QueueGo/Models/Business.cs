using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace QueueGo.Models
{
    public class Business
    {
        public int BusinessId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string BusinessType { get; set; }

        public string ApprovalStatus { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<BusinessMember> BusinessMembers { get; set; }
            = new List<BusinessMember>();

        public ICollection<Branch> Branches { get; set; }
            = new List<Branch>();

        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();
    }
}

