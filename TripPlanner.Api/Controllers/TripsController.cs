using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TripsController : ControllerBase
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 50;

    private readonly TripPlannerContext _db;

    public TripsController(TripPlannerContext db)
    {
        _db = db;
    }

    // ------------------------------------------------------------
    // GET /trips  - רשימה עם סינון, מיון ועימוד (הכול במסד הנתונים)
    // ------------------------------------------------------------
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TripDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TripDto>>> GetAll([FromQuery] TripQuery q)
    {
        // שלב 1: בדיקת ערכים לא הגיוניים
        if (q.MinPrice != null && q.MaxPrice != null && q.MinPrice > q.MaxPrice)
            return BadRequest(new ErrorDto("מחיר המינימום גדול ממחיר המקסימום"));

        if (q.FromDate != null && q.ToDate != null && q.FromDate > q.ToDate)
            return BadRequest(new ErrorDto("תאריך ההתחלה מאוחר מתאריך הסיום"));

        var sortBy = string.IsNullOrWhiteSpace(q.SortBy) ? "date" : q.SortBy.ToLower();
        var sortDir = string.IsNullOrWhiteSpace(q.SortDir) ? "asc" : q.SortDir.ToLower();

        if (sortBy != "date" && sortBy != "price")
            return BadRequest(new ErrorDto("sortBy יכול להיות date או price בלבד"));
        if (sortDir != "asc" && sortDir != "desc")
            return BadRequest(new ErrorDto("sortDir יכול להיות asc או desc בלבד"));

        // עמוד קטן מ-1 הופך ל-1. גודל עמוד לא תקין הופך לברירת מחדל. גודל גדול מדי מוגבל למקסימום
        var page = q.Page < 1 ? 1 : q.Page;
        var pageSize = q.PageSize < 1 ? DefaultPageSize : q.PageSize;
        if (pageSize > MaxPageSize)
            pageSize = MaxPageSize;

        // שלב 2: סינון (עדיין לא הולכים למסד, רק בונים את השאילתה)
        IQueryable<Trip> query = _db.Trips.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Destination))
        {
            var destination = q.Destination.Trim();
            query = query.Where(t => t.Destination.Contains(destination));
        }
        if (q.MinPrice != null)
        {
            var minPrice = q.MinPrice.Value;
            query = query.Where(t => t.Price >= minPrice);
        }
        if (q.MaxPrice != null)
        {
            var maxPrice = q.MaxPrice.Value;
            query = query.Where(t => t.Price <= maxPrice);
        }
        if (q.FromDate != null)
        {
            var fromDate = q.FromDate.Value;
            query = query.Where(t => t.Date >= fromDate);
        }
        if (q.ToDate != null)
        {
            var toDate = q.ToDate.Value;
            query = query.Where(t => t.Date <= toDate);
        }

        // שלב 3: Count (אחרי סינון ולפני עימוד)
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        // שלב 4: מיון. בסוף תמיד ThenBy(t => t.Id) כדי שהסדר יהיה יציב
        // (שני טיולים באותו מחיר לא יתחלפו בין עמודים)
        if (sortBy == "price" && sortDir == "desc")
            query = query.OrderByDescending(t => t.Price).ThenBy(t => t.Id);
        else if (sortBy == "price")
            query = query.OrderBy(t => t.Price).ThenBy(t => t.Id);
        else if (sortDir == "desc")
            query = query.OrderByDescending(t => t.Date).ThenBy(t => t.Id);
        else
            query = query.OrderBy(t => t.Date).ThenBy(t => t.Id);

        // שלב 5: עימוד
        var pageQuery = query.Skip((page - 1) * pageSize).Take(pageSize);

        // שלב 6: הפיכה ל-DTO ורק עכשיו פונים למסד
        var dtoQuery = SelectTripDto(pageQuery);
        Console.WriteLine("SQL של GET /trips:");
        Console.WriteLine(dtoQuery.ToQueryString());   // צפייה ב-SQL (דרישת המורה)
        var items = await dtoQuery.ToListAsync();

        return Ok(new PagedResult<TripDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    // ------------------------------------------------------------
    // GET /trips/available - טיולים שעדיין יש בהם מקום
    // ------------------------------------------------------------
    [HttpGet("available")]
    [ProducesResponseType(typeof(List<TripDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TripDto>>> GetAvailable()
    {
        var query = _db.Trips
            .AsNoTracking()
            .Where(t => t.MaxPeople - t.Bookings
                                       .Where(b => b.Status == BookingStatus.Active)
                                       .Sum(b => b.People) > 0)   // נשארו מקומות
            .OrderBy(t => t.Date)
            .ThenBy(t => t.Id);

        return Ok(await SelectTripDto(query).ToListAsync());
    }

    // ------------------------------------------------------------
    // GET /trips/5 - טיול בודד
    // ------------------------------------------------------------
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TripDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TripDto>> GetById(int id)
    {
        var trip = await GetTripDto(id);
        if (trip == null)
            return NotFound(new ErrorDto("הטיול לא נמצא"));

        return Ok(trip);
    }

    // ------------------------------------------------------------
    // POST /trips - הוספת טיול (אדמינית בלבד)
    // ------------------------------------------------------------
    [HttpPost]
    [ProducesResponseType(typeof(TripDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(TripSaveDto dto, [FromHeader(Name = "X-User-Id")] int? userId)
    {
        var adminError = await CheckAdmin(userId);
        if (adminError != null)
            return adminError;

        if (dto.Date <= DateTime.Now)
            return BadRequest(new ErrorDto("תאריך הטיול חייב להיות בעתיד"));

        var tags = await LoadTags(dto.TagIds);
        if (tags == null)
            return BadRequest(new ErrorDto("אחת התגיות שנשלחו לא קיימת"));

        var trip = new Trip
        {
            Name = dto.Name,
            Destination = dto.Destination,
            Date = dto.Date,
            Price = dto.Price,
            MaxPeople = dto.MaxPeople,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            Tags = tags
        };

        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();

        var result = await GetTripDto(trip.Id);
        return Created($"/trips/{trip.Id}", result);
    }

    // ------------------------------------------------------------
    // PUT /trips/5 - עדכון טיול (אדמינית בלבד, חסום אם יש נרשמים)
    // ------------------------------------------------------------
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TripDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, TripSaveDto dto, [FromHeader(Name = "X-User-Id")] int? userId)
    {
        var adminError = await CheckAdmin(userId);
        if (adminError != null)
            return adminError;

        var trip = await _db.Trips.Include(t => t.Tags).FirstOrDefaultAsync(t => t.Id == id);
        if (trip == null)
            return NotFound(new ErrorDto("הטיול לא נמצא"));

        var hasRegistrants = await _db.Bookings.AnyAsync(b => b.TripId == id && b.Status == BookingStatus.Active);
        if (hasRegistrants)
            return Conflict(new ErrorDto("אי אפשר לערוך טיול שיש לו נרשמים"));

        if (dto.Date <= DateTime.Now)
            return BadRequest(new ErrorDto("תאריך הטיול חייב להיות בעתיד"));

        var tags = await LoadTags(dto.TagIds);
        if (tags == null)
            return BadRequest(new ErrorDto("אחת התגיות שנשלחו לא קיימת"));

        trip.Name = dto.Name;
        trip.Destination = dto.Destination;
        trip.Date = dto.Date;
        trip.Price = dto.Price;
        trip.MaxPeople = dto.MaxPeople;
        trip.Description = dto.Description;
        trip.ImageUrl = dto.ImageUrl;

        trip.Tags.Clear();
        trip.Tags.AddRange(tags);

        await _db.SaveChangesAsync();

        return Ok(await GetTripDto(id));
    }

    // ------------------------------------------------------------
    // DELETE /trips/5 - מחיקת טיול (אדמינית בלבד, חסום אם יש נרשמים)
    // ------------------------------------------------------------
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, [FromHeader(Name = "X-User-Id")] int? userId)
    {
        var adminError = await CheckAdmin(userId);
        if (adminError != null)
            return adminError;

        var trip = await _db.Trips
            .Include(t => t.Tags)
            .Include(t => t.Bookings)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip == null)
            return NotFound(new ErrorDto("הטיול לא נמצא"));

        if (trip.Bookings.Any(b => b.Status == BookingStatus.Active))
            return Conflict(new ErrorDto("אי אפשר למחוק טיול שיש לו נרשמים"));

        // טרנזקציה: או ששני המחיקות מצליחות, או ששתיהן מתבטלות
        using var transaction = await _db.Database.BeginTransactionAsync();

        _db.Bookings.RemoveRange(trip.Bookings);   // קודם מוחקים הזמנות מבוטלות של הטיול
        await _db.SaveChangesAsync();

        _db.Trips.Remove(trip);                    // ואז את הטיול (וקישורי התגיות שלו)
        await _db.SaveChangesAsync();

        await transaction.CommitAsync();
        return NoContent();
    }

    // ============================================================
    // פונקציות עזר פרטיות
    // ============================================================

    // בודקת שהקריאה הגיעה מאדמינית. מחזירה null אם הכול בסדר, אחרת את תשובת השגיאה
    private async Task<IActionResult?> CheckAdmin(int? userId)
    {
        if (userId == null)
            return Unauthorized(new ErrorDto("חסרה כותרת X-User-Id. יש להתחבר קודם"));

        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId.Value);
        if (user == null)
            return Unauthorized(new ErrorDto("המשתמשת לא קיימת"));

        if (user.Role != UserRole.Admin)
            return StatusCode(StatusCodes.Status403Forbidden, new ErrorDto("רק אדמינית יכולה לבצע פעולה זו"));

        return null;
    }

    // טוענת את התגיות לפי מספרים. אם אחת לא קיימת מחזירה null
    private async Task<List<Tag>?> LoadTags(List<int> tagIds)
    {
        var distinctIds = tagIds.Distinct().ToList();
        var tags = await _db.Tags.Where(t => distinctIds.Contains(t.Id)).ToListAsync();

        if (tags.Count != distinctIds.Count)
            return null;

        return tags;
    }

    // מחזירה טיול בודד כ-DTO
    private async Task<TripDto?> GetTripDto(int id)
    {
        var query = _db.Trips.AsNoTracking().Where(t => t.Id == id);
        return await SelectTripDto(query).FirstOrDefaultAsync();
    }

    // "תבנית" שהופכת שאילתה של Trip לשאילתה של TripDto.
    // כל החישוב (סכום הנרשמים) נעשה ב-SQL ולא בזיכרון
    private static IQueryable<TripDto> SelectTripDto(IQueryable<Trip> trips)
    {
        return trips.Select(t => new TripDto
        {
            Id = t.Id,
            Name = t.Name,
            Destination = t.Destination,
            Date = t.Date,
            Price = t.Price,
            MaxPeople = t.MaxPeople,
            Description = t.Description,
            ImageUrl = t.ImageUrl,
            RegisteredPeople = t.Bookings
                                .Where(b => b.Status == BookingStatus.Active)
                                .Sum(b => b.People),
            Tags = t.Tags.Select(tag => tag.Name).ToList()
        });
    }
}
