using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskIT.Api.Services;

public class TicketService : ITicketService {
  private readonly AppDbContext _context;

  public TicketService(AppDbContext context) {
    _context = context;
  }

  public async Task<IEnumerable<Ticket>> GetTicketsAsync(TicketStatus? status, TicketPriority? priority, string? q,
    string? sort, string? dir) {
    var query = _context.Tickets
      .Include(t => t.ReportedBy)
      .Include(t => t.AssignedTo)
      .Include(t => t.Computer)
      .AsQueryable();

    if (status.HasValue) {
      query = query.Where(t => t.Status == status.Value);
    }

    if (priority.HasValue) {
      query = query.Where(t => t.Priority == priority.Value);
    }

    if (!string.IsNullOrEmpty(q)) {
      query = query.Where(t => t.Title.Contains(q) || t.Description.Contains(q));
    }

    var ascending = dir == "asc";

    query = sort switch {
      "createdAt" => ascending ? query.OrderBy(t => t.CreatedAt) : query.OrderByDescending(t => t.CreatedAt),
      "priority" => ascending ? query.OrderBy(t => t.Priority) : query.OrderByDescending(t => t.Priority),
      "status" => ascending ? query.OrderBy(t => t.Status) : query.OrderByDescending(t => t.Status),
      _ => query.OrderByDescending(t => t.CreatedAt) // default, also covers unknown sort values
    };

    return await query.ToListAsync();
  }

  public async Task<Ticket?> GetTicketByIdAsync(string ticketId) {
    return await _context.Tickets
      .Include(t => t.ReportedBy)
      .Include(t => t.AssignedTo)
      .Include(t => t.Computer)
      .Include(t => t.Comments)
      .ThenInclude(c => c.Author)
      .FirstOrDefaultAsync(t => t.Id == ticketId);
  }

  public async Task<Ticket> CreateTicketAsync(string reporterId, CreateTicketDto dto) {
    var ticket = new Ticket {
      Title = dto.Title,
      Description = dto.Description,
      Priority = dto.Priority,
      ReportedById = reporterId,
      ComputerId = dto.ComputerId,
      Status = TicketStatus.OPEN
    };

    _context.Tickets.Add(ticket);
    await _context.SaveChangesAsync();
    return ticket;
  }

  public async Task<Ticket?> UpdateTicketAsync(string ticketId, UpdateTicketDto dto) {
    var ticket = await _context.Tickets.FindAsync(ticketId);
    if (ticket == null)
      return null;

    if (dto.Title != null)
      ticket.Title = dto.Title;
    if (dto.Description != null)
      ticket.Description = dto.Description;
    if (dto.Status.HasValue) {
      ticket.Status = dto.Status.Value;
      if (dto.Status.Value == TicketStatus.RESOLVED || dto.Status.Value == TicketStatus.CLOSED) {
        ticket.ResolvedAt = DateTime.UtcNow;
      }
    }

    if (dto.Priority.HasValue)
      ticket.Priority = dto.Priority.Value;
    if (dto.AssignedToId != null)
      ticket.AssignedToId = dto.AssignedToId;
    if (dto.ComputerId != null)
      ticket.ComputerId = dto.ComputerId;

    ticket.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return ticket;
  }

  public async Task<Ticket?> AssignTicketAsync(string ticketId, string assigneeId) {
    return await UpdateTicketAsync(ticketId, new UpdateTicketDto { AssignedToId = assigneeId });
  }

  public Task<Ticket?> UpdateTicketStatusAsync(string ticketId, TicketStatus status) {
    return UpdateTicketAsync(ticketId, new UpdateTicketDto { Status = status });
  }

  public async Task<TicketComment?> AddCommentAsync(string ticketId, string authorId, CreateTicketCommentDto dto) {
    var ticket = await _context.Tickets.FindAsync(ticketId);
    if (ticket == null)
      return null;

    var comment = new TicketComment {
      TicketId = ticketId,
      AuthorId = authorId,
      Body = dto.Body
    };

    _context.TicketComments.Add(comment);
    await _context.SaveChangesAsync();
    return comment;
  }

  public Task<IEnumerable<Ticket>?> GetTicketsByUserIdAsync(string currentUserId) {
    return _context.Tickets
      .Where(t => t.ReportedById == currentUserId)
      .Include(t => t.ReportedBy)
      .Include(t => t.AssignedTo)
      .Include(t => t.Computer)
      .OrderByDescending(t => t.CreatedAt)
      .ToListAsync()
      .ContinueWith(task => (IEnumerable<Ticket>?)task.Result);
  }
}
