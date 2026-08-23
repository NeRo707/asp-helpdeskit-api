using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.Interfaces;

public interface ITicketService {
  Task<IEnumerable<Ticket>> GetTicketsAsync();
  Task<Ticket?> GetTicketByIdAsync(string id);
  Task<Ticket> CreateTicketAsync(string reporterId, CreateTicketDto dto);
  Task<Ticket?> UpdateTicketAsync(string id, UpdateTicketDto dto);
  Task<TicketComment?> AddCommentAsync(string ticketId, string authorId, CreateTicketCommentDto dto);
  Task<IEnumerable<Ticket>?> GetTicketsByUserIdAsync(string currentUserId);
}
