using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Ticket_Management_BackendExam.Data;
using Ticket_Management_BackendExam.DTOs;
using Ticket_Management_BackendExam.Models;

namespace Ticket_Management_BackendExam.Controllers;

[ApiController]
[Route("tickets")]
[Authorize]
public class TicketsController : ControllerBase
{

    #region CONSTRUCTOR 
    private readonly ApplicationDbContext _context;

    public TicketsController(ApplicationDbContext context)
    {
        _context = context;
    }

    #endregion


    #region GET TICKET

    [HttpGet]
    public async Task<IActionResult> GetTickets()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var query = _context.Tickets.AsQueryable();

        if (role == "SUPPORT")
            query = query.Where(t => t.AssignedTo == userId);

        if (role == "USER")
            query = query.Where(t => t.CreatedBy == userId);

        return Ok(await query.ToListAsync());
    }
    #endregion


    #region CREATE TICKET

    [HttpPost]
    [Authorize(Roles = "USER,MANAGER")]
    public async Task<IActionResult> CreateTicket(CreateTicketDTO dto)
    {
        if (dto.Title.Length < 5 || dto.Description.Length < 10)
            return BadRequest();

        if (!new[] { "LOW", "MEDIUM", "HIGH" }.Contains(dto.Priority))
            return BadRequest();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            CreatedBy = userId
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return StatusCode(201, ticket);
    }
    #endregion


    #region ASSIGN TICKET


    [HttpPatch("{id}/assign")]
    [Authorize(Roles = "MANAGER,SUPPORT")]
    public async Task<IActionResult> AssignTicket(int id, AssignDTO dto)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        var user = await _context.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == dto.UserId);

        if (user == null || user.Role.Name == "USER")
            return BadRequest();

        ticket.AssignedTo = user.Id;
        await _context.SaveChangesAsync();

        var updated = await _context.Tickets
            .Include(t => t.CreatedByUser).ThenInclude(u => u.Role)
            .Include(t => t.AssignedToUser).ThenInclude(u => u.Role)
            .FirstAsync(t => t.Id == id);

        return Ok(new
        {
            id = updated.Id,
            title = updated.Title,
            description = updated.Description,
            status = updated.Status,
            priority = updated.Priority,
            created_by = new
            {
                id = updated.CreatedByUser.Id,
                name = updated.CreatedByUser.Name,
                email = updated.CreatedByUser.Email,
                role = new
                {
                    id = updated.CreatedByUser.Role.Id,
                    name = updated.CreatedByUser.Role.Name
                },
                created_at = updated.CreatedByUser.CreatedAt
            },
            assigned_to = new
            {
                id = updated.AssignedToUser.Id,
                name = updated.AssignedToUser.Name,
                email = updated.AssignedToUser.Email,
                role = new
                {
                    id = updated.AssignedToUser.Role.Id,
                    name = updated.AssignedToUser.Role.Name
                },
                created_at = updated.AssignedToUser.CreatedAt
            },
            created_at = updated.CreatedAt
        });
    }
    #endregion


    #region UPDATE STATUS
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "MANAGER,SUPPORT")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateStatusDTO dto)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        var allowed = new[]
        {
            ("OPEN","IN_PROGRESS"),
            ("IN_PROGRESS","RESOLVED"),
            ("RESOLVED","CLOSED")
        };

        if (!allowed.Any(x => x.Item1 == ticket.Status && x.Item2 == dto.Status))
            return BadRequest();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        _context.TicketStatusLogs.Add(new TicketStatusLog
        {
            TicketId = id,
            OldStatus = ticket.Status,
            NewStatus = dto.Status,
            ChangedBy = userId
        });

        ticket.Status = dto.Status;
        await _context.SaveChangesAsync();

        return Ok(ticket);
    }
    #endregion


    #region DELETE

    [HttpDelete("{id}")]
    [Authorize(Roles = "MANAGER")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion
}