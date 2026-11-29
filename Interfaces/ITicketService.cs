using HelpdeskIT.Api.Models;

namespace HelpdeskIT.Api.Interfaces;

public interface ITicketService {
  Task<IEnumerable<Ticket>> GetTicketsAsync(
    TicketStatus? status,
    TicketPriority? priority,
    string? q,
    string? by,
    string? sort,
    string? dir,
    string currentUserId,
    bool canViewAll);
  Task<Ticket?> GetTicketByIdAsync(string ticketId, string currentUserId, bool canViewAll);
  Task<Ticket> CreateTicketAsync(string reporterId, CreateTicketDto dto);
  Task<Ticket?> UpdateTicketAsync(string ticketId, UpdateTicketDto dto);
  Task<Ticket?> UpdateTicketStatusAsync(string ticketId, TicketStatus status);
  Task<Ticket?> AssignTicketAsync(string ticketId, string assigneeId);
  Task<TicketComment?> AddCommentAsync(
    string ticketId,
    string authorId,
    CreateTicketCommentDto dto,
    bool canViewAll);
  Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(string currentUserId);
}
