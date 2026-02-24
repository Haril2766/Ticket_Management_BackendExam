using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_Management_BackendExam.Data;
using Ticket_Management_BackendExam.DTOs;
using Ticket_Management_BackendExam.Models;

namespace Ticket_Management_BackendExam.Controllers;

[ApiController]
[Route("users")]
[Authorize(Roles = "MANAGER")]
public class UsersController : ControllerBase
{

    #region CONSTRUCTOR
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    #endregion

    #region GET
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Include(u => u.Role)
            .Select(u => new
            {
                id = u.Id,
                name = u.Name,
                email = u.Email,
                role = new
                {
                    id = u.Role.Id,
                    name = u.Role.Name
                },
                created_at = u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }
    #endregion

    #region CREATE
    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserDTO dto)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role);
        if (role == null)
            return BadRequest();

        var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
        if (exists)
            return BadRequest();

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            RoleId = role.Id
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return StatusCode(201, new
        {
            id = user.Id,
            name = user.Name,
            email = user.Email,
            role = new
            {
                id = role.Id,
                name = role.Name
            },
            created_at = user.CreatedAt
        });
    }
    #endregion


    
}