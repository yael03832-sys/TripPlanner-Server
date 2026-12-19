namespace TripPlanner.Api.Models;

public class Trip
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Destination { get; set; } = "";
    public DateTime Date { get; set; }

    public decimal Price { get; set; }

    public int MaxPeople { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    // טיול אחד - הזמנות רבות
    public List<Booking> Bookings { get; set; } = new();

    // רבים-לרבים: טיול אחד - תגיות רבות, ותגית אחת - טיולים רבים
    public List<Tag> Tags { get; set; } = new();

    // מאפיין מחושב (1): האם הטיול כבר עבר. אין לו set, ולכן הוא לא נשמר במסד
    public bool IsPast => Date < DateTime.Now;
}
