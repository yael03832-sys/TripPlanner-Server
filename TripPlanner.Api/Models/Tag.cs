namespace TripPlanner.Api.Models;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // רבים-לרבים מול Trip
    public List<Trip> Trips { get; set; } = new();
}
