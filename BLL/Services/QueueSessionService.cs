using QueueGo.BLL.Constants;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public class QueueSessionService : IQueueSessionService
    {
        private readonly IQueueSessionRepository _sessions;

        public QueueSessionService(IQueueSessionRepository sessions)
        {
            _sessions = sessions;
        }

        public async Task<List<QueueSessionListItemDto>> GetSessionsAsync(int? serviceId = null, string? status = null)
        {
            var sessions = await _sessions.GetAllAsync(serviceId, status);

            return sessions.Select(s => new QueueSessionListItemDto
            {
                QueueSessionId = s.QueueSessionId,
                ServiceId = s.ServiceId,
                BusinessName = s.Service.Branch.Business.Name,
                BranchName = s.Service.Branch.Name,
                ServiceName = s.Service.Name,
                SessionDate = s.SessionDate,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Status = s.Status,
                WaitingCount = s.Tickets.Count(t => t.Status == TicketStatus.Waiting),
                TotalTickets = s.Tickets.Count
            }).ToList();
        }

        public async Task<QueueInfoDto> GetQueueInfoAsync(int queueSessionId)
        {
            var s = await _sessions.GetByIdAsync(queueSessionId)
                ?? throw new QueueNotFoundException("Queue session was not found.");

            var tickets = s.Tickets.OrderBy(t => t.TicketNumber).ToList();
            var waiting = tickets.Count(t => t.Status == TicketStatus.Waiting);
            var current = tickets.FirstOrDefault(t => t.Status == TicketStatus.Serving)
                          ?? tickets.FirstOrDefault(t => t.Status == TicketStatus.Called);

            return new QueueInfoDto
            {
                QueueSessionId = s.QueueSessionId,
                BusinessName = s.Service.Branch.Business.Name,
                BranchName = s.Service.Branch.Name,
                ServiceName = s.Service.Name,
                AverageDurationMinutes = s.Service.AverageDuration,
                SessionDate = s.SessionDate,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Status = s.Status,
                WaitingCount = waiting,
                CompletedCount = tickets.Count(t => t.Status == TicketStatus.Completed),
                CancelledCount = tickets.Count(t => t.Status == TicketStatus.Cancelled),
                EstimatedWaitMinutes = waiting * s.Service.AverageDuration,
                CurrentTicket = current is null ? null : TicketService.ToDto(current),
                Tickets = tickets.Select(TicketService.ToDto).ToList()
            };
        }

        public async Task<List<ServiceOptionDto>> GetServiceOptionsAsync()
        {
            var services = await _sessions.GetActiveServicesAsync();
            return services.Select(s => new ServiceOptionDto
            {
                ServiceId = s.ServiceId,
                DisplayName = $"{s.Branch.Business.Name} - {s.Branch.Name} - {s.Name}"
            }).ToList();
        }

        public async Task<int> CreateSessionAsync(CreateQueueSessionDto dto)
        {
            var service = await _sessions.GetServiceAsync(dto.ServiceId)
                ?? throw new QueueBusinessException("The selected service does not exist.");

            if (!service.IsActive)
                throw new QueueBusinessException("Cannot open a queue for an inactive service.");

            var date = dto.SessionDate.Date;
            if (date < DateTime.Today)
                throw new QueueBusinessException("Session date cannot be in the past.");

            if (dto.StartTime < TimeSpan.Zero || dto.StartTime >= TimeSpan.FromHours(24))
                throw new QueueBusinessException("Start time must be a valid time of day.");

            if (await _sessions.ExistsOpenSessionAsync(dto.ServiceId, date))
                throw new QueueBusinessException("This service already has an open session on that date.");

            var session = new QueueSession
            {
                ServiceId = dto.ServiceId,
                SessionDate = date,
                StartTime = dto.StartTime,
                Status = QueueSessionStatus.Open
            };

            await _sessions.AddAsync(session);
            await _sessions.SaveChangesAsync();
            return session.QueueSessionId;
        }

        public async Task CloseSessionAsync(int queueSessionId)
        {
            var session = await _sessions.GetByIdAsync(queueSessionId)
                ?? throw new QueueNotFoundException("Queue session was not found.");

            if (session.Status == QueueSessionStatus.Closed)
                throw new QueueBusinessException("The session is already closed.");

            if (session.Tickets.Any(t => t.Status == TicketStatus.Serving))
                throw new QueueBusinessException("Finish or cancel the ticket being served before closing the session.");

            foreach (var ticket in session.Tickets.Where(t =>
                         t.Status == TicketStatus.Waiting || t.Status == TicketStatus.Called))
            {
                ticket.Status = TicketStatus.Cancelled;
            }

            session.Status = QueueSessionStatus.Closed;
            session.EndTime = DateTime.Now.TimeOfDay;

            await _sessions.SaveChangesAsync();
        }
    }
}
