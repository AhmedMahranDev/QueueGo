using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.DAL.Models;

namespace QueueGo.BLL.Services;

public sealed class DemoBusinessService : IBusinessService
{
    private static readonly List<Business> Businesses = new()
    {
        new Business
        {
            BusinessId = 1,
            Name = "QueueGo Health Clinic",
            Description = "A sample clinic demonstrating appointment and queue management.",
            BusinessType = "Healthcare",
            ApprovalStatus = "Approved",
            CreatedAt = new DateTime(2026, 1, 15)
        },
        new Business
        {
            BusinessId = 2,
            Name = "Campus Service Center",
            Description = "A presentation-ready example for student services and support desks.",
            BusinessType = "Education",
            ApprovalStatus = "Approved",
            CreatedAt = new DateTime(2026, 2, 1)
        }
    };

    public Task<IEnumerable<Business>> GetApprovedAsync()
        => Task.FromResult<IEnumerable<Business>>(Businesses);

    public Task<Business?> GetApprovedByIdAsync(int businessId)
        => Task.FromResult(Businesses.FirstOrDefault(b => b.BusinessId == businessId));

    public Task<IEnumerable<Business>> GetPendingAsync(int adminId) => Unavailable<IEnumerable<Business>>();
    public Task<Business> CreateAsync(string name, string description, string businessType, int ownerId) => Unavailable<Business>();
    public Task<bool> IsOwnerAsync(int businessId, int userId) => Task.FromResult(false);
    public Task<Business?> GetOwnedBusinessAsync(int businessId, int ownerId) => Task.FromResult<Business?>(null);
    public Task UpdateAsync(int businessId, string name, string description, string businessType, int ownerId) => Unavailable();
    public Task DeleteAsync(int businessId, int ownerId) => Unavailable();
    public Task ApproveAsync(int businessId, int adminId) => Unavailable();
    public Task RejectAsync(int businessId, int adminId) => Unavailable();

    private static Task Unavailable() => Task.FromException(new InvalidOperationException(DemoModeMessages.WriteUnavailable));
    private static Task<T> Unavailable<T>() => Task.FromException<T>(new InvalidOperationException(DemoModeMessages.WriteUnavailable));
}

public sealed class DemoBranchService : IBranchService
{
    private static readonly List<BranchDto> Branches = new()
    {
        new BranchDto { BranchId = 1, BusinessId = 1, Name = "Main Clinic Branch", Address = "12 University Avenue", PhoneNumber = "+1 555 0100" },
        new BranchDto { BranchId = 2, BusinessId = 2, Name = "Student Services Desk", Address = "Campus Administration Building", PhoneNumber = "+1 555 0200" }
    };

    public Task<BranchDto> GetByIdAsync(int branchId) => Task.FromResult(Find(branchId));
    public Task<IReadOnlyList<BranchDto>> GetByBusinessAsync(int businessId)
        => Task.FromResult<IReadOnlyList<BranchDto>>(Branches.Where(b => b.BusinessId == businessId).ToList());
    public Task<BranchDto> CreateAsync(CreateBranchDto dto) => Unavailable<BranchDto>();
    public Task<BranchDto> CreateDefaultBranchAsync(int businessId) => Unavailable<BranchDto>();
    public Task<BranchDto> UpdateAsync(UpdateBranchDto dto) => Unavailable<BranchDto>();
    public Task DeleteAsync(int branchId) => Task.FromException(new CatalogException(CatalogErrorType.Validation, DemoModeMessages.WriteUnavailable));

    private static BranchDto Find(int id) => Branches.FirstOrDefault(b => b.BranchId == id)
        ?? throw CatalogException.NotFound("The demo branch was not found.");
    private static Task<T> Unavailable<T>() => Task.FromException<T>(new CatalogException(CatalogErrorType.Validation, DemoModeMessages.WriteUnavailable));
}

public sealed class DemoServiceService : IServiceService
{
    private static readonly List<ServiceDto> Services = new()
    {
        new ServiceDto { ServiceId = 1, BranchId = 1, Name = "General Consultation", Description = "Demo consultation queue", AverageDuration = 15, IsActive = true },
        new ServiceDto { ServiceId = 2, BranchId = 2, Name = "Student Support", Description = "Demo student support queue", AverageDuration = 10, IsActive = true }
    };

    public Task<ServiceDto> GetByIdAsync(int serviceId) => Task.FromResult(Find(serviceId));
    public Task<IReadOnlyList<ServiceDto>> GetByBranchAsync(int branchId, bool activeOnly = false)
        => Task.FromResult<IReadOnlyList<ServiceDto>>(Services.Where(s => s.BranchId == branchId && (!activeOnly || s.IsActive)).ToList());
    public Task<IReadOnlyList<ServiceDto>> GetByBusinessAsync(int businessId, bool activeOnly = false)
        => Task.FromResult<IReadOnlyList<ServiceDto>>(Services.Where(s => (businessId == 1 && s.BranchId == 1) || (businessId == 2 && s.BranchId == 2)).Where(s => !activeOnly || s.IsActive).ToList());
    public Task<ServiceDto> CreateAsync(CreateServiceDto dto) => Unavailable<ServiceDto>();
    public Task<ServiceDto> UpdateAsync(UpdateServiceDto dto) => Unavailable<ServiceDto>();
    public Task ActivateAsync(int serviceId) => Unavailable();
    public Task DeactivateAsync(int serviceId) => Unavailable();
    public Task DeleteAsync(int serviceId) => Unavailable();

    private static ServiceDto Find(int id) => Services.FirstOrDefault(s => s.ServiceId == id)
        ?? throw CatalogException.NotFound("The demo service was not found.");
    private static Task Unavailable() => Task.FromException(new CatalogException(CatalogErrorType.Validation, DemoModeMessages.WriteUnavailable));
    private static Task<T> Unavailable<T>() => Task.FromException<T>(new CatalogException(CatalogErrorType.Validation, DemoModeMessages.WriteUnavailable));
}

public sealed class DemoQueueSessionService : IQueueSessionService
{
    private static readonly List<QueueSessionListItemDto> Sessions = new()
    {
        new QueueSessionListItemDto { QueueSessionId = 1, ServiceId = 1, BusinessName = "QueueGo Health Clinic", BranchName = "Main Clinic Branch", ServiceName = "General Consultation", SessionDate = new DateTime(2026, 6, 15), StartTime = new TimeSpan(9, 0, 0), Status = "Open", WaitingCount = 3, TotalTickets = 5 },
        new QueueSessionListItemDto { QueueSessionId = 2, ServiceId = 2, BusinessName = "Campus Service Center", BranchName = "Student Services Desk", ServiceName = "Student Support", SessionDate = new DateTime(2026, 6, 15), StartTime = new TimeSpan(10, 0, 0), Status = "Closed", WaitingCount = 0, TotalTickets = 8, EndTime = new TimeSpan(16, 0, 0) }
    };

    public Task<List<QueueSessionListItemDto>> GetSessionsAsync(int? serviceId = null, string? status = null)
        => Task.FromResult(Sessions.Where(s => (!serviceId.HasValue || s.ServiceId == serviceId) && (string.IsNullOrWhiteSpace(status) || s.Status == status)).ToList());

    public Task<QueueInfoDto> GetQueueInfoAsync(int queueSessionId)
    {
        var session = Sessions.FirstOrDefault(s => s.QueueSessionId == queueSessionId)
            ?? throw new QueueNotFoundException("The demo queue session was not found.");
        var tickets = session.QueueSessionId == 1
            ? new List<TicketDto>
            {
                new() { TicketId = 1, QueueSessionId = 1, TicketNumber = 101, UserId = 1, UserName = "Demo Visitor", Status = "Waiting", CreatedAt = DateTime.UtcNow.AddMinutes(-24) },
                new() { TicketId = 2, QueueSessionId = 1, TicketNumber = 102, UserId = 2, UserName = "Presentation Guest", Status = "Called", CreatedAt = DateTime.UtcNow.AddMinutes(-18) }
            }
            : new List<TicketDto>();
        return Task.FromResult(new QueueInfoDto
        {
            QueueSessionId = session.QueueSessionId, BusinessName = session.BusinessName, BranchName = session.BranchName, ServiceName = session.ServiceName,
            AverageDurationMinutes = session.QueueSessionId == 1 ? 15 : 10, SessionDate = session.SessionDate, StartTime = session.StartTime, EndTime = session.EndTime,
            Status = session.Status, WaitingCount = session.WaitingCount, CompletedCount = session.QueueSessionId == 1 ? 2 : 8, CancelledCount = 0,
            EstimatedWaitMinutes = session.WaitingCount * (session.QueueSessionId == 1 ? 15 : 10), CurrentTicket = tickets.FirstOrDefault(t => t.Status == "Called"), Tickets = tickets
        });
    }

    public Task<List<ServiceOptionDto>> GetServiceOptionsAsync() => Task.FromResult(new List<ServiceOptionDto> { new() { ServiceId = 1, DisplayName = "QueueGo Health Clinic - General Consultation" }, new() { ServiceId = 2, DisplayName = "Campus Service Center - Student Support" } });
    public Task<int> CreateSessionAsync(CreateQueueSessionDto dto) => Task.FromException<int>(new QueueBusinessException(DemoModeMessages.WriteUnavailable));
    public Task CloseSessionAsync(int queueSessionId) => Task.FromException(new QueueBusinessException(DemoModeMessages.WriteUnavailable));
}

public sealed class DemoTicketService : ITicketService
{
    public Task<TicketDto> IssueTicketAsync(IssueTicketDto dto) => Unavailable<TicketDto>();
    public Task<TicketDto> GetTicketAsync(int ticketId) => Task.FromException<TicketDto>(new QueueNotFoundException("Ticket details are unavailable in Demo Mode."));
    public Task<List<TicketDto>> GetUserTicketsAsync(int userId) => Unavailable<List<TicketDto>>();
    public Task<TicketDto?> CallNextAsync(int queueSessionId) => Unavailable<TicketDto?>();
    public Task StartServingAsync(int ticketId) => Unavailable();
    public Task CompleteAsync(int ticketId) => Unavailable();
    public Task CancelAsync(int ticketId) => Unavailable();
    private static Task Unavailable() => Task.FromException(new QueueBusinessException(DemoModeMessages.WriteUnavailable));
    private static Task<T> Unavailable<T>() => Task.FromException<T>(new QueueBusinessException(DemoModeMessages.WriteUnavailable));
}

public sealed class DemoBusinessMemberService : IBusinessMemberService
{
    public Task<IEnumerable<BusinessMember>> GetMembersAsync(int businessId, int ownerId) => Unavailable<IEnumerable<BusinessMember>>();
    public Task<bool> IsMemberAsync(int businessId, int userId) => Unavailable<bool>();
    public Task AddMemberAsync(int businessId, int userId, int ownerId) => Unavailable();
    public Task RemoveMemberAsync(int businessId, int userId, int ownerId) => Unavailable();
    private static Task Unavailable() => Task.FromException(new InvalidOperationException(DemoModeMessages.WriteUnavailable));
    private static Task<T> Unavailable<T>() => Task.FromException<T>(new InvalidOperationException(DemoModeMessages.WriteUnavailable));
}

public sealed class DemoReviewService : IReviewService
{
    public Task<BusinessReviewsSummaryDto> GetBusinessReviewsAsync(int businessId) => Task.FromResult(new BusinessReviewsSummaryDto { BusinessId = businessId, AverageRating = 4.8, TotalReviews = 2, Reviews = new List<ReviewItemDto> { new() { ReviewId = 1, UserId = 1, ReviewerName = "Demo Visitor", Rating = 5, Comment = "Friendly and efficient service.", CreatedAt = new DateTime(2026, 5, 20) }, new() { ReviewId = 2, UserId = 2, ReviewerName = "Presentation Guest", Rating = 4, Comment = "A clear queue experience.", CreatedAt = new DateTime(2026, 5, 28) } } });
    public Task SubmitReviewAsync(CreateReviewDto dto) => Task.FromException(new InvalidOperationException(DemoModeMessages.WriteUnavailable));
}

public sealed class DemoUserRoleService : IUserRoleService
{
    public Task<IEnumerable<UserRole>> GetUserRolesAsync(int userId) => Task.FromResult<IEnumerable<UserRole>>(Array.Empty<UserRole>());
    public Task AssignRoleAsync(AssignRoleDto dto) => Task.FromException(new InvalidOperationException(DemoModeMessages.WriteUnavailable));
    public Task RemoveRoleAsync(int userId, int roleId) => Task.FromException(new InvalidOperationException(DemoModeMessages.WriteUnavailable));
}

public static class DemoModeMessages
{
    public const string WriteUnavailable = "This operation is unavailable in Demo Mode. No data is persisted.";
}
