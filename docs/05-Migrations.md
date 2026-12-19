# Migrations – צעד אחרי צעד

**למה לא צירפתי את קבצי ה-Migrations בתוך ה-ZIP?** את הקבצים האלה יוצר הכלי של EF (`dotnet ef`), והוא מחשב אותם מהקוד. אין לי כאן .NET ולכן לא יכולתי להריץ אותו. אפשר לכתוב אותם ידנית, אבל אם יש טעות קטנה אחת בקובץ ה-Snapshot, ה-Migration השלישי שלך (אחרי שהמורה תשנה דרישה) יכלול פעולות שגויות ויכול להישבר. לכן עדיף שהכלי ייצור אותם: זה לוקח 3 דקות, והתוצאה מובטחת נכונה. בנוסף, המורה דורשת שתסבירי מה ראית, ושאחד ה-Migrations ייעשה אחרי שינוי דרישה שהיא תקבע, כך שגם ה-ZIP המושלם ביותר לא יכול להכיל את השלישי.

## מה זה Migration (אנלוגיה)
כמו "קומיט" ב-Git, אבל למסד: כל Migration הוא צעד אחד בהיסטוריה של המסד. `Add` יוצר את הקובץ, ו-`Update` מריץ אותו על המסד.

## הכנה
בטרמינל, בתוך `TripPlanner.Api` (אותה תיקייה שבה נמצא ה-csproj). פעם אחת: `dotnet tool install --global dotnet-ef`.

## Migration 1 – מבנה הטבלאות
1. פותחות `Data/TripPlannerContext.cs` ומחפשות את השורה:
   ```csharp
   SeedData(modelBuilder);
   ```
   שמות לפניה `//`, כך שתיראה: `// SeedData(modelBuilder);`
2. שומרות (Ctrl+S) ומריצות:
   ```
   dotnet ef migrations add InitialCreate
   ```
3. **מה אמור לקרות:** נוצרת תיקיית `Migrations` ובה שלושה קבצים: `..._InitialCreate.cs`, `..._InitialCreate.Designer.cs`, `TripPlannerContextModelSnapshot.cs`. בסוף ההדפסה: `Done.`
4. **להסתכל ולהבין:** פותחות את `..._InitialCreate.cs`. בפונקציה `Up` מופיעות `CreateTable` לכל טבלה. מחפשות:
   - `Users` עם `CreateIndex ... unique: true` על `Name` (האינדקס הייחודי)
   - `Price` עם `precision: 18, scale: 2`
   - `Status`/`Role` כ-`nvarchar(20)` (המחרוזת)
   - הטבלה `TagTrip` (רבים-לרבים)
   - מפתחות זרים (`ForeignKey`) בטבלת `Bookings`

## Migration 2 – נתוני התחלה (Seed)
1. מוציאות את ה-`//` מהשורה, כך שתחזור להיות `SeedData(modelBuilder);`
2. שומרות ומריצות:
   ```
   dotnet ef migrations add AddSeedData
   ```
3. **להסתכל:** בקובץ `..._AddSeedData.cs` יש רק `InsertData` (ללא `CreateTable`). בגלל שהטבלאות כבר קיימות ב-Migration 1.

## יצירת המסד
```
dotnet ef database update
```
מסתיים ב-`Done.` ועכשיו המסד קיים עם טבלאות ונתונים. (פעולה זו מריצה את כל ה-Migrations לפי הסדר.)

## Migration 3 – אחרי שינוי דרישה
**זה השלב שהמורה קובעת.** היא תבקש שינוי באמצע העבודה (למשל "הוסיפי שדה ... לטיול"). אז:
1. משנות את הקוד (למשל מוסיפות Property ל-`Trip`).
2. מריצות (בחרי שם שמתאר את השינוי):
   ```
   dotnet ef migrations add AddDifficultyToTrip
   dotnet ef database update
   ```
3. בקובץ שנוצר תראי `AddColumn`.

**תרגול מראש (אם רוצות לראות איך זה נראה, ואפשר למחוק אחר כך):** מוסיפות ל-`Trip.cs` שורה `public int Difficulty { get; set; }`, מריצות `migrations add` ו-`database update`, מסתכלות בקובץ ובטבלה `Trips` (עמודה חדשה). אם לא רוצות לשמור: `dotnet ef database update AddSeedData` (חוזר אחורה), `dotnet ef migrations remove` (מוחק את ה-Migration האחרון), ומוחקות את השורה מ-`Trip.cs`.
**שימי לב:** כל שינוי כזה משנה את ה-API, והמורה אמרה שאחרי הקפאת ה-API לא משנות שמות שדות בלי אישור.

## בדיקה שהכול תקין
- `dotnet ef migrations list` מציג את כל ה-Migrations (צריך לפחות שלושה בסוף).
- בטבלה `__EFMigrationsHistory` במסד יש שורה לכל Migration שרץ.
- בהגשה: מראות את תיקיית `Migrations` עם שלושה Migrations לפחות.

## אם משהו השתבש
| בעיה | פתרון |
|---|---|
| נתתי שם Migration לא טוב | `dotnet ef migrations remove` (רק אם עוד לא הרצת `database update` עליו) |
| `There is already an object named...` | `dotnet ef database drop`, ואז `database update` |
| ה-Seed נכנס כבר ב-Migration 1 | שכחת להסתיר את השורה. `migrations remove` פעמיים (או מוחקות את התיקייה ו-`database drop`) ומתחילות מחדש |
| אני עושה הכול בבת אחת ולא איכפת לי | אפשר, אבל אז יהיה רק Migration אחד. המורה דורשת שלושה, ולכן כדאי לפי השלבים |
