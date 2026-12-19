namespace TripPlanner.Api.Dtos;

public class DestinationStatDto
{
    public string Destination { get; set; } = "";
    public int TotalPeople { get; set; }
}

public class TripPopularityDto
{
    public int TripId { get; set; }
    public string TripName { get; set; } = "";
    public string Destination { get; set; } = "";
    public int TotalPeople { get; set; }
}

public class TripRevenueDto
{
    public int TripId { get; set; }
    public string TripName { get; set; } = "";
    public decimal Revenue { get; set; }
}
