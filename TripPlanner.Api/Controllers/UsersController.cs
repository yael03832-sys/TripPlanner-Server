using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Controllers;

// שימי לב: ב-login אין טוקן. זה בכוונה, לפי דף הדרישות של המורה
[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly TripPlannerContext _db;

    public UsersController(TripPlannerContext db)
    {
        _db = db;
    }

    // POST /users - הרשמה
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var name = dto.Name.Trim();

        var exists = await _db.Users.AnyAsync(u => u.Name == name);
        if (exists)
            return Conflict(new ErrorDto("שם המשתמש כבר קיים"));

        var user = new User
        {
            Name = name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),   // מצפינים!
            Role = UserRole.User                                           // הרשמה רגילה תמיד יוצרת משתמשת רגילה
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Created($"/users/{user.Id}", new UserDto { Id = user.Id, Name = user.Name, Role = user.Role });
    }

    // GET /users
    [HttpGet]
    [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserDto>>> GetAll()
    {
        var users = await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => new UserDto { Id = u.Id, Name = u.Name, Role = u.Role })
            .ToListAsync();

        return Ok(users);
    }

    // GET /users/inactive - משתמשות בלי אף הזמנה
    [HttpGet("inactive")]
    [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserDto>>> GetInactive()
    {
        var users = await _db.Users
            .AsNoTracking()
            .Where(u => !u.Bookings.Any())
            .OrderBy(u => u.Id)
            .Select(u => new UserDto { Id = u.Id, Name = u.Name, Role = u.Role })
            .ToListAsync();

        return Ok(users);
    }

    // GET /users/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UserDto { Id = u.Id, Name = u.Name, Role = u.Role })
            .FirstOrDefaultAsync();

        if (user == null)
            return NotFound(new ErrorDto("המשתמשת לא נמצאה"));

        return Ok(user);
    }

    // GET /users/5/history - היסטוריית הזמנות
    [HttpGet("{id:int}/history")]
    [ProducesResponseType(typeof(List<HistoryItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<HistoryItemDto>>> GetHistory(int id)
    {
        var userExists = await _db.Users.AnyAsync(u => u.Id == id);
        if (!userExists)
            return NotFound(new ErrorDto("המשתמשת לא נמצאה"));

        var history = await _db.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == id)
            .OrderByDescending(b => b.CreatedAt)
            .ThenBy(b => b.Id)
            .Select(b => new HistoryItemDto
            {
                BookingId = b.Id,
                TripId = b.TripId,
                TripName = b.Trip.Name,
                Destination = b.Trip.Destination,
                TripDate = b.Trip.Date,
                People = b.People,
                TotalPrice = b.People * b.Trip.Price,
                Status = b.Status,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();

        return Ok(history);
    }
}
