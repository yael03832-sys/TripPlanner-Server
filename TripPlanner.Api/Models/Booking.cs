namespace TripPlanner.Api.Models;

public class Booking
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int TripId { get; set; }
    public Trip Trip { get; set; } = null!;

    public int People { get; set; }

    public DateTime CreatedAt { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Active;

    // מאפיין מחושב (2): המחיר הכולל של ההזמנה. עובד רק אם הטיול נטען (Include)
    public decimal TotalPrice => Trip is null ? 0 : People * Trip.Price;
}
