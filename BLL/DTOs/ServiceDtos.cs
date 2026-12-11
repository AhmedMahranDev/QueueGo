namespace QueueGo.BLL.DTOs
{
    public class ServiceDto
    {
        public int ServiceId { get; set; }

        public int BranchId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        /// <summary>Average duration of one customer, in minutes.</summary>
        public int AverageDuration { get; set; }

        public bool IsActive { get; set; }
    }

    public class CreateServiceDto
    {
        public int BranchId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int AverageDuration { get; set; }
    }

    public class UpdateServiceDto
    {
        public int ServiceId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int AverageDuration { get; set; }
    }
}
