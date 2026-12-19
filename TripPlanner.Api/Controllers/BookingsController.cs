using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class BookingsController : ControllerBase
{
    private readonly TripPlannerContext _db;

    public BookingsController(TripPlannerContext db)
    {
        _db = db;
    }

    // GET /bookings?userId=2 - ההזמנות של משתמשת
    [HttpGet]
    [ProducesResponseType(typeof(List<BookingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<BookingDto>>> GetByUser([FromQuery] int userId)
    {
        if (userId <= 0)
            return BadRequest(new ErrorDto("חובה לשלוח userId תקין"));

        var userExists = await _db.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            return NotFound(new ErrorDto("המשתמשת לא נמצאה"));

        // Include = להביא גם את הטיול. ThenInclude = ומתוך הטיול גם את התגיות
        var bookings = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Trip)
                .ThenInclude(t => t.Tags)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ThenBy(b => b.Id)
            .ToListAsync();

        var result = bookings.Select(ToBookingDto).ToList();
        return Ok(result);
    }

    // POST /bookings - הרשמה לטיול
    [HttpPost]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateBookingDto dto)
    {
        // 1. המשתמשת קיימת?
        var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId);
        if (!userExists)
            return NotFound(new ErrorDto("המשתמשת לא נמצאה"));

        // 2. הטיול קיים?
        var trip = await _db.Trips.Include(t => t.Tags).FirstOrDefaultAsync(t => t.Id == dto.TripId);
        if (trip == null)
            return NotFound(new ErrorDto("הטיול לא נמצא"));

        // 3. חוק לבחירה: אי אפשר להירשם לטיול שכבר עבר
        if (trip.IsPast)
            return BadRequest(new ErrorDto("אי אפשר להירשם לטיול שכבר עבר"));

        // 4. חוק חובה: אי אפשר להירשם פעמיים לאותו טיול
        var alreadyRegistered = await _db.Bookings.AnyAsync(b =>
            b.UserId == dto.UserId && b.TripId == dto.TripId && b.Status == BookingStatus.Active);
        if (alreadyRegistered)
            return Conflict(new ErrorDto("את כבר רשומה לטיול הזה"));

        // 5. חוק לבחירה: מספר מקומות מקסימלי
        var registered = await _db.Bookings
            .Where(b => b.TripId == dto.TripId && b.Status == BookingStatus.Active)
            .SumAsync(b => b.People);
        var seatsLeft = trip.MaxPeople - registered;
        if (dto.People > seatsLeft)
            return Conflict(new ErrorDto($"אין מספיק מקומות בטיול. נשארו {seatsLeft} מקומות"));

        // 6. הכול תקין - יוצרים הזמנה
        var booking = new Booking
        {
            UserId = dto.UserId,
            Trip = trip,
            People = dto.People,
            CreatedAt = DateTime.UtcNow,
            Status = BookingStatus.Active
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return Created($"/bookings/{booking.Id}", ToBookingDto(booking));
    }

    // DELETE /bookings/5 - ביטול הרשמה (משנים סטטוס ל-Cancelled, לא מוחקים את השורה)
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(MessageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new ErrorDto("ההזמנה לא נמצאה"));

        if (booking.Status == BookingStatus.Cancelled)
            return Conflict(new ErrorDto("ההזמנה כבר בוטלה"));

        booking.Status = BookingStatus.Cancelled;
        await _db.SaveChangesAsync();

        return Ok(new MessageDto("ההזמנה בוטלה בהצלחה"));
    }

    // הופכת הזמנה (שהטיול והתגיות שלה כבר נטענו) ל-DTO
    private static BookingDto ToBookingDto(Booking b)
    {
        return new BookingDto
        {
            Id = b.Id,
            UserId = b.UserId,
            TripId = b.TripId,
            TripName = b.Trip.Name,
            Destination = b.Trip.Destination,
            TripDate = b.Trip.Date,
            TripPrice = b.Trip.Price,
            ImageUrl = b.Trip.ImageUrl,
            Tags = b.Trip.Tags.Select(t => t.Name).ToList(),
            People = b.People,
            TotalPrice = b.TotalPrice,
            Status = b.Status,
            CreatedAt = b.CreatedAt
        };
    }
}
