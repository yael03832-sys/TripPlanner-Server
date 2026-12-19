using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Api.Dtos;

// מה שמחזירים ללקוח על טיול
public class TripDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Destination { get; set; } = "";
    public DateTime Date { get; set; }
    public decimal Price { get; set; }
    public int MaxPeople { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int RegisteredPeople { get; set; }          // סכום האנשים בהזמנות פעילות
    public List<string> Tags { get; set; } = new();

    // מאפיינים מחושבים (3 ו-4): נחשבים מהשדות שכבר קיימים
    public int AvailableSeats => MaxPeople - RegisteredPeople;
    public bool IsPast => Date < DateTime.Now;
}

// מה שהלקוח שולח כדי ליצור או לעדכן טיול (השדות החובה מסומנים)
public class TripSaveDto
{
    [Required(ErrorMessage = "חובה למלא שם טיול")]
    [MaxLength(100, ErrorMessage = "שם הטיול ארוך מדי (עד 100 תווים)")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "חובה למלא יעד")]
    [MaxLength(100, ErrorMessage = "היעד ארוך מדי (עד 100 תווים)")]
    public string Destination { get; set; } = "";

    // אם לא נשלח תאריך, הערך יהיה שנת 1 - והשרת יחזיר שגיאה "התאריך חייב להיות בעתיד"
    public DateTime Date { get; set; }

    // מאפיין עם ולידציה: המחיר לא יכול להיות שלילי או אפס
    [Range(0.01, 100000, ErrorMessage = "המחיר חייב להיות בין 0.01 ל-100000")]
    public decimal Price { get; set; }

    [Range(1, 500, ErrorMessage = "מספר המקומות חייב להיות בין 1 ל-500")]
    public int MaxPeople { get; set; }

    [MaxLength(1000, ErrorMessage = "התיאור ארוך מדי (עד 1000 תווים)")]
    public string? Description { get; set; }

    [MaxLength(500, ErrorMessage = "כתובת התמונה ארוכה מדי (עד 500 תווים)")]
    public string? ImageUrl { get; set; }

    // מספרי התגיות של הטיול (למשל [1, 3])
    public List<int> TagIds { get; set; } = new();
}

// פרמטרי הסינון, המיון והעימוד של GET /trips
public class TripQuery
{
    public string? Destination { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SortBy { get; set; }      // "date" או "price"
    public string? SortDir { get; set; }     // "asc" או "desc"
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
