namespace TripPlanner.Api.Dtos;

// הודעת שגיאה אחידה - הלקוח מציג את Message
public class ErrorDto
{
    public string Message { get; set; }

    public ErrorDto(string message)
    {
        Message = message;
    }
}

// הודעת הצלחה פשוטה
public class MessageDto
{
    public string Message { get; set; }

    public MessageDto(string message)
    {
        Message = message;
    }
}

// מבנה התשובה של רשימה עם עימוד
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
