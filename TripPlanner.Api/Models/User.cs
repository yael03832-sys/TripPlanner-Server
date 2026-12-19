namespace TripPlanner.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";   // לא שומרים סיסמה רגילה, רק גרסה מוצפנת
    public UserRole Role { get; set; } = UserRole.User;

    //קשר של יחיד לרבים למשתמשת אחת הרבה הזמנות)
    public List<Booking> Bookings { get; set; } = new();
}
