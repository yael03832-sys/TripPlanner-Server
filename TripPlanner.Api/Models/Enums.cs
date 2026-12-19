namespace TripPlanner.Api.Models;

// תפקיד של משתמשת. נשמר במסד כמילה ("User" / "Admin")
public enum UserRole
{
    User,
    Admin
}

// מצב של הזמנה. ביטול הזמנה = שינוי ל-Cancelled (לא מוחקים את השורה)
public enum BookingStatus
{
    Active,
    Cancelled
}
