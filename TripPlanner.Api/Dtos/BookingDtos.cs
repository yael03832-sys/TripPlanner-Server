using System.ComponentModel.DataAnnotations;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Dtos;

// מה שהלקוח שולח כדי להירשם לטיול
public class CreateBookingDto
{
    [Range(1, int.MaxValue, ErrorMessage = "חובה לשלוח מספר משתמשת תקין")]
    public int UserId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "חובה לשלוח מספר טיול תקין")]
    public int TripId { get; set; }

    // מאפיין עם ולידציה: כמות האנשים חיובית ועד 10 (הטווח שבחרנו, לפי דרישות המורה)
    [Range(1, 10, ErrorMessage = "אפשר להזמין בין 1 ל-10 אנשים בהזמנה אחת")]
    public int People { get; set; }
}

// הזמנה עם פרטי הטיול
public class BookingDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TripId { get; set; }
    public string TripName { get; set; } = "";
    public string Destination { get; set; } = "";
    public DateTime TripDate { get; set; }
    public decimal TripPrice { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Tags { get; set; } = new();
    public int People { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

// שורה בהיסטוריה של משתמשת (שטוח, בלי רשימות בפנים)
public class HistoryItemDto
{
    public int BookingId { get; set; }
    public int TripId { get; set; }
    public string TripName { get; set; } = "";
    public string Destination { get; set; } = "";
    public DateTime TripDate { get; set; }
    public int People { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
