using QueueGo.BLL.DTOs;

namespace QueueGo.BLL.Interfaces
{
    public interface IQueueSessionService
    {
        Task<List<QueueSessionListItemDto>> GetSessionsAsync(int? serviceId = null, string? status = null);
        Task<QueueInfoDto> GetQueueInfoAsync(int queueSessionId);
        Task<List<ServiceOptionDto>> GetServiceOptionsAsync();
        Task<int> CreateSessionAsync(CreateQueueSessionDto dto);

        /// <summary>Closes the session: cancels Waiting/Called tickets; refuses while a ticket is being served.</summary>
        Task CloseSessionAsync(int queueSessionId);
    }
}
