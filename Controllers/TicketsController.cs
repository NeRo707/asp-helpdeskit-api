using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using HelpdeskIT.Api.Interfaces;
using HelpdeskIT.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskIT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase {
  private readonly ITicketService _ticketService;

  public TicketsController(ITicketService ticketService) {
    _ticketService = ticketService;
  }

  [HttpGet]
  public async Task<IActionResult> GetTickets(
    [FromQuery] TicketStatus? status,
    [FromQuery] TicketPriority? priority,
    [FromQuery] string? q,
    [FromQuery] string? by,
    [FromQuery] string? sort,
    [FromQuery] string? dir) {
    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
      return Unauthorized();

    var tickets = await _ticketService.GetTicketsAsync(
      status,
      priority,
      q,
      by,
      sort,
      dir,
      currentUserId,
      CanViewAllTickets());
    return Ok(tickets);
  }

  //TODO: Implement filtering by user ID for non-admin users
  [HttpGet("my")]
  public async Task<IActionResult> GetMyTickets() {
    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    if (string.IsNullOrEmpty(currentUserId))
      return Unauthorized();

    var tickets = await _ticketService.GetTicketsByUserIdAsync(currentUserId);
    return Ok(tickets);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetTicket(string id) {
    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
      return Unauthorized();

    var ticket = await _ticketService.GetTicketByIdAsync(
      id,
      currentUserId,
      CanViewAllTickets());
    if (ticket == null)
      return NotFound();
    return Ok(ticket);
  }

  [HttpPost]
  public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto) {
    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    if (string.IsNullOrEmpty(currentUserId))
      return Unauthorized();

    var ticket = await _ticketService.CreateTicketAsync(currentUserId, dto);
    return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> UpdateTicket(string id, [FromBody] UpdateTicketDto dto) {
    var ticket = await _ticketService.UpdateTicketAsync(id, dto);
    if (ticket == null)
      return NotFound();
    return Ok(ticket);
  }

  [HttpPut("status")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> UpdateTicketStatus([FromBody] UpdateStatusDTO dto) {
    var ticket = await _ticketService.UpdateTicketStatusAsync(dto.TicketId, dto.Status);
    if (ticket == null)
      return NotFound();
    return Ok(ticket);
  }

  [HttpPut("assign")]
  [Authorize(Roles = "ADMIN,TECHNICIAN")]
  public async Task<IActionResult> AssignTicket([FromBody] AssignTicketDTO dto) {
    var ticket = await _ticketService.AssignTicketAsync(dto.TicketId, dto.AssignedToId);
    if (ticket == null)
      return NotFound();
    return Ok(ticket);
  }

  [HttpPost("{id}/comments")]
  public async Task<IActionResult> AddComment(string id, [FromBody] CreateTicketCommentDto dto) {
    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    if (string.IsNullOrEmpty(currentUserId))
      return Unauthorized();

    var comment = await _ticketService.AddCommentAsync(
      id,
      currentUserId,
      dto,
      CanViewAllTickets());
    if (comment == null)
      return NotFound();

    return Ok(comment);
  }

  private bool CanViewAllTickets() =>
    User.IsInRole("ADMIN") || User.IsInRole("TECHNICIAN");

  private string? GetCurrentUserId() =>
    User.FindFirstValue(ClaimTypes.NameIdentifier) ??
    User.FindFirstValue(JwtRegisteredClaimNames.Sub);
}
