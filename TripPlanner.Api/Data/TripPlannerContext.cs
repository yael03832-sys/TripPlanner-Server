using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Data;

public class TripPlannerContext : DbContext
{
    public TripPlannerContext(DbContextOptions<TripPlannerContext> options) : base(options)
    {
    }

    // כל DbSet הוא טבלה במסד
    public DbSet<User> Users => Set<User>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- User ----------
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Name).IsUnique();                       // שם משתמש ייחודי
            entity.Property(u => u.Name).IsRequired().HasMaxLength(50);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);  // נשמר כמילה
        });

        // ---------- Trip ----------
        modelBuilder.Entity<Trip>(entity =>
        {
            entity.Property(t => t.Name).IsRequired().HasMaxLength(100);
            entity.Property(t => t.Destination).IsRequired().HasMaxLength(100);
            entity.Property(t => t.Description).HasMaxLength(1000);
            entity.Property(t => t.ImageUrl).HasMaxLength(500);
            entity.Property(t => t.Price).HasPrecision(18, 2);            // עד 18 ספרות, 2 אחרי הנקודה
        });

        // ---------- Tag ----------
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
        });

        // ---------- Booking ----------
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);  // נשמר כמילה

            // הזמנה שייכת למשתמשת אחת, ולמשתמשת יש הזמנות רבות
            entity.HasOne(b => b.User)
                  .WithMany(u => u.Bookings)
                  .HasForeignKey(b => b.UserId);

            // הזמנה שייכת לטיול אחד, ולטיול יש הזמנות רבות
            entity.HasOne(b => b.Trip)
                  .WithMany(t => t.Bookings)
                  .HasForeignKey(b => b.TripId);
        });

        // ---------- רבים-לרבים: Trip <-> Tag ----------
        // EF יוצר לבד טבלת קישור בשם TagTrip עם העמודות TagsId ו-TripsId
        modelBuilder.Entity<Trip>()
            .HasMany(t => t.Tags)
            .WithMany(t => t.Trips);

        // ---------- נתוני התחלה (Seed) ----------
        // לצורך שלושת ה-Migrations: ראו את הסבר השלבים ב-README.
        // בשלב Migration 1 משאירים את השורה הבאה בהערה, ובשלב Migration 2 מוציאים מהערה.
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // סיסמאות ההתחלה (מוצפנות עם BCrypt): admin => Admin123 , כל השאר => User1234
        const string adminHash = "$2b$11$dhGrHucwf/2v/vbF6nv6NOEconEXIdwS5bRqQJus7gJ/YWokXd8Am";
        const string userHash = "$2b$11$x3B0T1lfU6yxlyIyzzg/XO82d.nm0GVUzjxs5GvO5ZztYj8LB.TVi";

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "admin", PasswordHash = adminHash, Role = UserRole.Admin },
            new User { Id = 2, Name = "yael", PasswordHash = userHash, Role = UserRole.User },
            new User { Id = 3, Name = "dana", PasswordHash = userHash, Role = UserRole.User },
            new User { Id = 4, Name = "noa", PasswordHash = userHash, Role = UserRole.User }   // בלי הזמנות
        );

        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = "משפחתי" },
            new Tag { Id = 2, Name = "קשה" },
            new Tag { Id = 3, Name = "נגיש" },
            new Tag { Id = 4, Name = "טבע" }
        );

        modelBuilder.Entity<Trip>().HasData(
            new Trip { Id = 1, Name = "טיול בגליל העליון", Destination = "גליל", Date = new DateTime(2027, 3, 20), Price = 250m, MaxPeople = 30, Description = "מסלול נעים בין נחלים ומפלים" },
            new Trip { Id = 2, Name = "סוף שבוע בים המלח", Destination = "ים המלח", Date = new DateTime(2027, 4, 10), Price = 400m, MaxPeople = 20, Description = "צפייה בזריחה ורחצה בים" },
            new Trip { Id = 3, Name = "מסלול נחל דוד", Destination = "עין גדי", Date = new DateTime(2027, 5, 5), Price = 180m, MaxPeople = 15, Description = "הליכה במסלול מים" },
            new Trip { Id = 4, Name = "סיור בירושלים העתיקה", Destination = "ירושלים", Date = new DateTime(2027, 6, 12), Price = 150m, MaxPeople = 25, Description = "סיור רגלי בעיר העתיקה" },
            new Trip { Id = 5, Name = "טיול שכבר עבר", Destination = "הנגב", Date = new DateTime(2026, 6, 15), Price = 220m, MaxPeople = 10, Description = "טיול לדוגמה שכבר התקיים" }
        );

        // טבלת הקישור: כל שורה אומרת "לטיול הזה יש התגית הזאת".
        modelBuilder.Entity<Trip>()
            .HasMany(t => t.Tags)
            .WithMany(t => t.Trips)
            .UsingEntity(j => j.HasData(
                new { TripsId = 1, TagsId = 1 },
                new { TripsId = 1, TagsId = 3 },
                new { TripsId = 1, TagsId = 4 },
                new { TripsId = 2, TagsId = 3 },
                new { TripsId = 3, TagsId = 2 },
                new { TripsId = 3, TagsId = 4 },
                new { TripsId = 4, TagsId = 1 },
                new { TripsId = 4, TagsId = 3 },
                new { TripsId = 5, TagsId = 2 },
                new { TripsId = 5, TagsId = 4 }
            ));

        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, UserId = 2, TripId = 1, People = 4, CreatedAt = new DateTime(2026, 11, 1), Status = BookingStatus.Active },
            new Booking { Id = 2, UserId = 3, TripId = 1, People = 2, CreatedAt = new DateTime(2026, 11, 2), Status = BookingStatus.Active },
            new Booking { Id = 3, UserId = 2, TripId = 2, People = 3, CreatedAt = new DateTime(2026, 11, 3), Status = BookingStatus.Active },
            new Booking { Id = 4, UserId = 3, TripId = 5, People = 2, CreatedAt = new DateTime(2026, 5, 20), Status = BookingStatus.Active },
            new Booking { Id = 5, UserId = 3, TripId = 3, People = 1, CreatedAt = new DateTime(2026, 11, 4), Status = BookingStatus.Cancelled }
        );
    }
}
