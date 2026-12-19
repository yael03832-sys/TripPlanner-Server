# Trip Planner – השרת (ASP.NET Core Web API + Entity Framework)

שרת לניהול טיולים, משתמשות והזמנות. משתמשת יכולה להירשם, להתחבר, לצפות בטיולים, להזמין מקומות ולבטל הזמנה. אדמינית מנהלת את הטיולים.

## מה בתיקייה
| נתיב | מה זה |
|---|---|
| `TripPlanner.Api/` | פרויקט השרת |
| `docs/00-תכנון-על-נייר.md` | שלב 0: סיפורי משתמש, טבלאות, קשרים, טבלת endpoints |
| `docs/01-הסבר-הקוד.md` | הסבר כל קובץ בשפה פשוטה |
| `docs/02-מסמך-החלטות.md` | כל ההחלטות ולמה (חשוב להגנה בעל פה!) |
| `docs/03-תרחישי-בדיקה.md` | רשימת בדיקות ל-Swagger |
| `docs/04-הרצה-ופתרון-שגיאות.md` | התקנה, הרצה, בדיקת בריאות ופתרון שגיאות |
| `docs/05-Migrations.md` | יצירת שלושת ה-Migrations צעד אחרי צעד |
| `docs/06-הסבר-על-ה-SQL.md` | הסבר על ה-SQL שנוצר משתי שאילתות |
| `docs/07-הכנה-להגנה.md` | תרגול ניבוי, שינויי דרישה ושאלות |

## הרצה (פירוט מלא ב-`docs/04-הרצה-ופתרון-שגיאות.md`)
דרוש: .NET 10 SDK, SQL Server LocalDB, והכלי `dotnet-ef` (`dotnet tool install --global dotnet-ef`).

בטרמינל בתוך `TripPlanner.Api`:
```
dotnet build
dotnet ef database update
dotnet run
```
השרת רץ על `http://localhost:5100`.
Swagger: `http://localhost:5100/swagger`

הלקוח (Angular) נמצא במאגר נפרד: `TripPlanner-Client`.

## Migrations (דרישה: לפחות שלושה)
קבצי ה-Migrations נמצאים בתיקייה `TripPlanner.Api/Migrations`, ולכן כדי ליצור את מסד הנתונים מספיק להריץ `dotnet ef database update`. הסבר מלא על השלבים ב-`docs/05-Migrations.md`.
1. Migration 1 (`InitialCreate`): מבנה הטבלאות.
2. Migration 2 (`AddSeedData`): נתוני התחלה.
3. Migration 3: אחרי שינוי דרישה באמצע העבודה.

## התחברות והרשאות (בכוונה פשוט, לפי דף הדרישות)
- אין טוקן. ה-login מחזיר את פרטי המשתמשת (בלי סיסמה).
- פעולות אדמינית (POST/PUT/DELETE על `/trips`) דורשות כותרת `X-User-Id` עם מספר המשתמשת. השרת בודק במסד שהמשתמשת קיימת ושהיא אדמינית.
- **החור המוכר:** כל אחת שיודעת מספר של אדמינית יכולה לשלוח אותו ולהתחזות. בשרת אמיתי היינו משתמשות בטוקן (JWT) שהשרת חותם עליו.

משתמשות לדוגמה (Seed):
| שם | סיסמה | תפקיד |
|---|---|---|
| admin | Admin123 | Admin (Id=1) |
| yael | User1234 | User (Id=2) |
| dana | User1234 | User (Id=3) |
| noa | User1234 | User (Id=4), בלי הזמנות |

## כל ה-Endpoints
| מתודה וכתובת | תפקיד | קודי תשובה |
|---|---|---|
| GET /trips | רשימה + סינון + מיון + עימוד | 200, 400 |
| GET /trips/available | טיולים שנשארו בהם מקומות (MaxPeople פחות נרשמים) | 200 |
| GET /trips/{id} | טיול בודד | 200, 404 |
| POST /trips | הוספה (אדמינית) | 201, 400, 401, 403 |
| PUT /trips/{id} | עדכון (אדמינית) | 200, 400, 401, 403, 404, 409 |
| DELETE /trips/{id} | מחיקה (אדמינית) | 204, 401, 403, 404, 409 |
| POST /users | הרשמה | 201, 400, 409 |
| POST /login | התחברות | 200, 400, 401 |
| GET /users | כל המשתמשות | 200 |
| GET /users/{id} | משתמשת בודדת | 200, 404 |
| GET /users/inactive | בלי אף הזמנה | 200 |
| GET /users/{id}/history | היסטוריית הזמנות | 200, 404 |
| GET /bookings?userId= | ההזמנות שלי | 200, 400, 404 |
| POST /bookings | הרשמה לטיול | 201, 400, 404, 409 |
| DELETE /bookings/{id} | ביטול הרשמה | 200, 404, 409 |
| GET /stats/destinations | נרשמים לכל יעד (GroupBy) | 200 |
| GET /stats/top-trips?n=5 | הטיולים הפופולריים | 200 |
| GET /stats/revenue | הכנסה לכל טיול | 200 |

## מבנה התשובות
- שגיאה: `{ "message": "טקסט שאפשר להציג למשתמשת" }`
- רשימת טיולים: `{ items, totalCount, page, pageSize, totalPages }`
- שגיאות ולידציה אוטומטיות (400 מה-DTO) מגיעות בפורמט של ASP.NET (`errors`).

## CORS
השרת מאשר בקשות מכל כתובת מקומית (`localhost` / `127.0.0.1` בכל פורט), כך שהלקוח ב-`http://localhost:4200` יכול לפנות אליו. ההגדרה נמצאת ב-`Program.cs`.
