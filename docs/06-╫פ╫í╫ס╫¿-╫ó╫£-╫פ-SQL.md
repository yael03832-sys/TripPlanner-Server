# הסבר על ה-SQL שנוצר (דרישה: שתי שאילתות + הסבר מה ראיתן)

**איך רואים:** מריצות `dotnet run`, ומפעילות ב-Swagger את `GET /trips` ואת `GET /stats/top-trips`. בקונסול של השרת מודפסים שני דברים:
1. שורות `Executed DbCommand (..ms)` עם ה-SQL (מהגדרת ה-Logging ב-appsettings).
2. ה-SQL עם הערכים בפנים (מ-`ToQueryString()` שבקוד).

> **שימי לב:** הדוגמאות כאן הן *בערך* מה שיופיע. EF מנסח אחרת מעט בין גרסאות. ההגשה צריכה להתבסס על מה שהקונסול שלך באמת מדפיס. את זה מחליפים בדוגמה האמיתית שיצאה לכן.

## שאילתה 1: GET /trips?destination=ים&sortBy=price&sortDir=desc&pageSize=2
בערך כך:
```sql
SELECT [t0].[Id], [t0].[Name], ... ,
       (SELECT COALESCE(SUM([b].[People]), 0)
        FROM [Bookings] AS [b]
        WHERE [t0].[Id] = [b].[TripId] AND [b].[Status] = N'Active') AS [RegisteredPeople]
FROM (
    SELECT [t].[Id], [t].[Name], ...
    FROM [Trips] AS [t]
    WHERE [t].[Destination] LIKE N'%ים%'
    ORDER BY [t].[Price] DESC, [t].[Id]
    OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
) AS [t0]
ORDER BY [t0].[Price] DESC, [t0].[Id]
```
**מה לראות ולהסביר (התאמה לקוד ב-C#):**
| ב-SQL | בקוד |
|---|---|
| `WHERE ... LIKE '%ים%'` | `Destination.Contains(...)` בסינון |
| `ORDER BY Price DESC, Id` | `OrderByDescending(Price).ThenBy(Id)` |
| `OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY` | `Skip((page-1)*pageSize).Take(pageSize)` |
| `SELECT COALESCE(SUM(People)...)` בתוך ה-SELECT | `RegisteredPeople = ...Sum(b => b.People)` – הסכום נעשה **במסד** |
| `Status = N'Active'` | `b.Status == BookingStatus.Active` (נשמר כמילה) |
| `COUNT(*)` בשאילתה נפרדת (בלוג) | `CountAsync()` |
**חשוב להסביר:** הכול נשלח בשאילתה אחת, והמסד מסנן, ממיין, מדלג ולוקח. השרת לא מחזיק את כל הטיולים בזיכרון.

## שאילתה 2: GET /stats/top-trips?n=2
בערך כך:
```sql
SELECT TOP(2) [t].[Id] AS [TripId], [t].[Name] AS [TripName], [t].[Destination],
       (SELECT COALESCE(SUM([b].[People]), 0) FROM [Bookings] AS [b]
        WHERE [t].[Id] = [b].[TripId] AND [b].[Status] = N'Active') AS [TotalPeople]
FROM [Trips] AS [t]
ORDER BY (SELECT COALESCE(SUM([b0].[People]), 0) FROM [Bookings] AS [b0]
          WHERE [t].[Id] = [b0].[TripId] AND [b0].[Status] = N'Active') DESC, [t].[Id]
```
**מה לראות:** `TOP(2)` = `Take(n)`. הסכום מחושב כשאילתה פנימית (subquery) לכל טיול. המיון לפי הסכום הוא גם ב-SQL.

## שאלה צפויה: "מה ההבדל אם היינו קוראות ToList לפני ה-Where?"
אז EF היה שולח `SELECT * FROM Trips` (הכול!), ומסנן בזיכרון של השרת. איטי, וגם סותר את הדרישה "הכול במסד".
