using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Controllers;

// כל הדוחות סופרים רק הזמנות פעילות (Active), ומחושבים במסד הנתונים
[ApiController]
[Route("[controller]")]
public class StatsController : ControllerBase
{
    private readonly TripPlannerContext _db;

    public StatsController(TripPlannerContext db)
    {
        _db = db;
    }

    // GET /stats/destinations - כמה אנשים נרשמו לכל יעד (GroupBy + Sum)
    [HttpGet("destinations")]
    [ProducesResponseType(typeof(List<DestinationStatDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DestinationStatDto>>> GetDestinations()
    {
        var result = await _db.Bookings
            .AsNoTracking()
            .Where(b => b.Status == BookingStatus.Active)
            .GroupBy(b => b.Trip.Destination)
            .Select(g => new DestinationStatDto
            {
                Destination = g.Key,
                TotalPeople = g.Sum(b => b.People)
            })
            .OrderByDescending(d => d.TotalPeople)
            .ThenBy(d => d.Destination)
            .ToListAsync();

        return Ok(result);
    }

    // GET /stats/top-trips?n=5 - הטיולים הפופולריים ביותר
    [HttpGet("top-trips")]
    [ProducesResponseType(typeof(List<TripPopularityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TripPopularityDto>>> GetTopTrips([FromQuery] int n = 5)
    {
        // n לא הגיוני? מתקנים: מינימום 1, מקסימום 20
        if (n < 1) n = 5;
        if (n > 20) n = 20;

        var query = _db.Trips
            .AsNoTracking()
            .Select(t => new TripPopularityDto
            {
                TripId = t.Id,
                TripName = t.Name,
                Destination = t.Destination,
                TotalPeople = t.Bookings
                               .Where(b => b.Status == BookingStatus.Active)
                               .Sum(b => b.People)
            })
            .OrderByDescending(x => x.TotalPeople)
            .ThenBy(x => x.TripId)
            .Take(n);

        Console.WriteLine("SQL של GET /stats/top-trips:");
        Console.WriteLine(query.ToQueryString());   // צפייה ב-SQL (דרישת המורה)

        return Ok(await query.ToListAsync());
    }

    // GET /stats/revenue - הכנסה לכל טיול
    [HttpGet("revenue")]
    [ProducesResponseType(typeof(List<TripRevenueDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TripRevenueDto>>> GetRevenue()
    {
        var result = await _db.Trips
            .AsNoTracking()
            .Select(t => new TripRevenueDto
            {
                TripId = t.Id,
                TripName = t.Name,
                Revenue = t.Bookings
                           .Where(b => b.Status == BookingStatus.Active)
                           .Sum(b => b.People * b.Trip.Price)
            })
            .OrderByDescending(r => r.Revenue)
            .ThenBy(r => r.TripId)
            .ToListAsync();

        return Ok(result);
    }
}
