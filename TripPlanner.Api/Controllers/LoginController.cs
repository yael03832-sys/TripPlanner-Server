using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;

namespace TripPlanner.Api.Controllers;

[ApiController]
public class LoginController : ControllerBase
{
    private readonly TripPlannerContext _db;

    public LoginController(TripPlannerContext db)
    {
        _db = db;
    }

    // POST /login - התחברות בסיסית, בלי טוקן (לפי דף הדרישות)
    [HttpPost("/login")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var name = dto.Name.Trim();
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Name == name);

        // אותה הודעה גם אם השם לא קיים וגם אם הסיסמה שגויה (לא מגלים מה מהם נכון)
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new ErrorDto("שם משתמש או סיסמה שגויים"));

        return Ok(new UserDto { Id = user.Id, Name = user.Name, Role = user.Role });
    }
}
