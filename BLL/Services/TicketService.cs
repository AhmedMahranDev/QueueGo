using Microsoft.EntityFrameworkCore;
using QueueGo.BLL.Constants;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _tickets;
        private readonly IQueueSessionRepository _sessions;

        public TicketService(ITicketRepository tickets, IQueueSessionRepository sessions)
        {
            _tickets = tickets;
            _sessions = sessions;
        }

        public async Task<TicketDto> IssueTicketAsync(IssueTicketDto dto)
        {
            var session = await _sessions.GetByIdAsync(dto.QueueSessionId)
                ?? throw new QueueNotFoundException("Queue session was not found.");

            if (session.Status != QueueSessionStatus.Open)
                throw new QueueBusinessException("This queue session is closed.");

            if (!session.Service.IsActive)
                throw new QueueBusinessException("This service is currently inactive.");

            if (!await _tickets.UserExistsAsync(dto.UserId))
                throw new QueueBusinessException("User was not found.");

            if (await _tickets.HasActiveTicketAsync(dto.QueueSessionId, dto.UserId))
                throw new QueueBusinessException("You already have an active ticket in this queue.");

            // The unique index (QueueSessionId, TicketNumber) protects against two users getting the
            // same number at the same moment, so on a collision we simply retry with a fresh number.
            const int maxAttempts = 3;
            for (var attempt = 1; ; attempt++)
            {
                var ticket = new Ticket
                {
                    QueueSessionId = dto.QueueSessionId,
                    UserId = dto.UserId,
                    TicketNumber = await _tickets.GetMaxTicketNumberAsync(dto.QueueSessionId) + 1,
                    Status = TicketStatus.Waiting,
                    CreatedAt = DateTime.UtcNow
                };

                await _tickets.AddAsync(ticket);
                try
                {
                    await _tickets.SaveChangesAsync();
                    return await GetTicketAsync(ticket.TicketId);
                }
                catch (DbUpdateException) when (attempt < maxAttempts)
                {
                    _tickets.Detach(ticket); // retry with a new number
                }
                catch (DbUpdateException)
                {
                    _tickets.Detach(ticket);
                    throw new QueueBusinessException("Could not issue the ticket right now, please try again.");
                }
            }
        }

        public async Task<TicketDto> GetTicketAsync(int ticketId)
        {
            var ticket = await _tickets.GetByIdAsync(ticketId)
                ?? throw new QueueNotFoundException("Ticket was not found.");

            var dto = ToDto(ticket);
            var session = await _sessions.GetByIdAsync(ticket.QueueSessionId);
            if (session is not null)
            {
                dto.BusinessName = session.Service.Branch.Business.Name;
                dto.BranchName = session.Service.Branch.Name;
                dto.ServiceName = session.Service.Name;
            }

            if (ticket.Status == TicketStatus.Waiting)
            {
                var ahead = await _tickets.CountWaitingAheadAsync(ticket.QueueSessionId, ticket.TicketNumber);
                dto.PeopleAhead = ahead;
                dto.EstimatedWaitMinutes = ahead * ticket.QueueSession.Service.AverageDuration;
            }

            return dto;
        }

        public async Task<List<TicketDto>> GetUserTicketsAsync(int userId)
        {
            var tickets = await _tickets.GetByUserAsync(userId);
            return tickets.Select(t =>
            {
                var dto = ToDto(t);
                dto.BusinessName = t.QueueSession.Service.Branch.Business.Name;
                dto.BranchName = t.QueueSession.Service.Branch.Name;
                dto.ServiceName = t.QueueSession.Service.Name;
                return dto;
            }).ToList();
        }

        public async Task<TicketDto?> CallNextAsync(int queueSessionId)
        {
            var session = await _sessions.GetByIdAsync(queueSessionId)
                ?? throw new QueueNotFoundException("Queue session was not found.");

            if (session.Status != QueueSessionStatus.Open)
                throw new QueueBusinessException("This queue session is closed.");

            if (session.Tickets.Any(t => t.Status == TicketStatus.Called || t.Status == TicketStatus.Serving))
                throw new QueueBusinessException("Finish or cancel the current ticket before calling the next one.");

            var next = session.Tickets
                .Where(t => t.Status == TicketStatus.Waiting)
                .OrderBy(t => t.TicketNumber)
                .FirstOrDefault();

            if (next is null)
                return null;

            next.Status = TicketStatus.Called;
            await _tickets.SaveChangesAsync();
            return ToDto(next);
        }

        public Task StartServingAsync(int ticketId) => ChangeStatusAsync(ticketId, TicketStatus.Serving);

        public Task CompleteAsync(int ticketId) => ChangeStatusAsync(ticketId, TicketStatus.Completed);

        public Task CancelAsync(int ticketId) => ChangeStatusAsync(ticketId, TicketStatus.Cancelled);

        private async Task ChangeStatusAsync(int ticketId, string newStatus)
        {
            var ticket = await _tickets.GetByIdAsync(ticketId)
                ?? throw new QueueNotFoundException("Ticket was not found.");

            if (!TicketStatus.CanTransition(ticket.Status, newStatus))
                throw new QueueBusinessException(
                    $"A ticket that is {ticket.Status} cannot become {newStatus}.");

            ticket.Status = newStatus;
            await _tickets.SaveChangesAsync();
        }

        internal static TicketDto ToDto(Ticket t) => new()
        {
            TicketId = t.TicketId,
            QueueSessionId = t.QueueSessionId,
            TicketNumber = t.TicketNumber,
            UserId = t.UserId,
            UserName = t.User?.FullName ?? string.Empty,
            Status = t.Status,
            CreatedAt = t.CreatedAt
        };
    }
}
