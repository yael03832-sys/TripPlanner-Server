using System.ComponentModel.DataAnnotations;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Dtos;

// מה שמחזירים על משתמשת. אין כאן סיסמה בכוונה!
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public UserRole Role { get; set; }
}

public class RegisterDto
{
    [Required(ErrorMessage = "חובה למלא שם משתמש")]
    [MaxLength(50, ErrorMessage = "שם המשתמש ארוך מדי (עד 50 תווים)")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "חובה למלא סיסמה")]
    [MinLength(4, ErrorMessage = "הסיסמה חייבת להיות לפחות 4 תווים")]
    [MaxLength(50, ErrorMessage = "הסיסמה ארוכה מדי (עד 50 תווים)")]
    public string Password { get; set; } = "";
}

public class LoginDto
{
    [Required(ErrorMessage = "חובה למלא שם משתמש")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "חובה למלא סיסמה")]
    public string Password { get; set; } = "";
}
