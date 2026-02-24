using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Ticket_Management_BackendExam.Data;
using Ticket_Management_BackendExam.DTOs;
using Ticket_Management_BackendExam.Models;

namespace Ticket_Management_BackendExam.Controllers;

[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    #region CONSTRUCTOR
    private readonly ApplicationDbContext _context;

    public CommentsController(ApplicationDbContext context)
    {
        _context = context;
    }
    #endregion


    #region ADD COMMENTS
    [HttpPost("tickets/{id}/comments")]
    public async Task<IActionResult> AddComment(int id, CommentDTO dto)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var role = User.FindFirstValue(ClaimTypes.Role);

        if (role == "USER" && ticket.CreatedBy != userId)
            return Forbid();

        if (role == "SUPPORT" && ticket.AssignedTo != userId)
            return Forbid();

        var comment = new TicketComment
        {
            TicketId = id,
            UserId = userId,
            Comment = dto.Comment
        };

        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync();

        return StatusCode(201, comment);
    }

    #endregion


    #region GET COMMENTS
    [HttpGet("tickets/{id}/comments")]
    public async Task<IActionResult> GetComments(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var role = User.FindFirstValue(ClaimTypes.Role);

        if (role == "USER" && ticket.CreatedBy != userId)
            return Forbid();

        if (role == "SUPPORT" && ticket.AssignedTo != userId)
            return Forbid();

        var comments = await _context.TicketComments
            .Where(c => c.TicketId == id)
            .Include(c => c.User)
            .ThenInclude(u => u.Role)
            .Select(c => new
            {
                id = c.Id,
                comment = c.Comment,
                user = new
                {
                    id = c.User.Id,
                    name = c.User.Name,
                    email = c.User.Email,
                    role = new
                    {
                        id = c.User.Role.Id,
                        name = c.User.Role.Name
                    },
                    created_at = c.User.CreatedAt
                },
                created_at = c.CreatedAt
            })
            .ToListAsync();

        return Ok(comments);
    }

    #endregion


    #region UPDATE COMMENTS

    [HttpPatch("comments/{id}")]
    public async Task<IActionResult> UpdateComment(int id, CommentDTO dto)
    {
        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null)
            return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var role = User.FindFirstValue(ClaimTypes.Role);

        if (role != "MANAGER" && comment.UserId != userId)
            return Forbid();

        comment.Comment = dto.Comment;
        await _context.SaveChangesAsync();

        return Ok(comment);
    }
    #endregion
    

    #region DELETE

    [HttpDelete("comments/{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null)
            return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var role = User.FindFirstValue(ClaimTypes.Role);

        if (role != "MANAGER" && comment.UserId != userId)
            return Forbid();

        _context.TicketComments.Remove(comment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
    #endregion
}