namespace QueueGo.Models
{
    public class Role
    {
       
            public int RoleId { get; set; }

            public string RoleName { get; set; }

            // Navigation Property
            public ICollection<UserRole> UserRoles { get; set; }
                = new List<UserRole>();
        
    }
}
