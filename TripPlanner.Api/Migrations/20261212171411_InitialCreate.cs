using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripPlanner.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Destination = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaxPeople = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TagTrip",
                columns: table => new
                {
                    TagsId = table.Column<int>(type: "int", nullable: false),
                    TripsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TagTrip", x => new { x.TagsId, x.TripsId });
                    table.ForeignKey(
                        name: "FK_TagTrip_Tags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TagTrip_Trips_TripsId",
                        column: x => x.TripsId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: false),
                    People = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "משפחתי" },
                    { 2, "קשה" },
                    { 3, "נגיש" },
                    { 4, "טבע" }
                });

            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "Date", "Description", "Destination", "ImageUrl", "MaxPeople", "Name", "Price" },
                values: new object[,]
                {
                    { 1, new DateTime(2027, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "מסלול נעים בין נחלים ומפלים", "גליל", null, 30, "טיול בגליל העליון", 250m },
                    { 2, new DateTime(2027, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "צפייה בזריחה ורחצה בים", "ים המלח", null, 20, "סוף שבוע בים המלח", 400m },
                    { 3, new DateTime(2027, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "הליכה במסלול מים", "עין גדי", null, 15, "מסלול נחל דוד", 180m },
                    { 4, new DateTime(2027, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "סיור רגלי בעיר העתיקה", "ירושלים", null, 25, "סיור בירושלים העתיקה", 150m },
                    { 5, new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "טיול לדוגמה שכבר התקיים", "הנגב", null, 10, "טיול שכבר עבר", 220m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Name", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 1, "admin", "$2b$11$dhGrHucwf/2v/vbF6nv6NOEconEXIdwS5bRqQJus7gJ/YWokXd8Am", "Admin" },
                    { 2, "yael", "$2b$11$x3B0T1lfU6yxlyIyzzg/XO82d.nm0GVUzjxs5GvO5ZztYj8LB.TVi", "User" },
                    { 3, "dana", "$2b$11$x3B0T1lfU6yxlyIyzzg/XO82d.nm0GVUzjxs5GvO5ZztYj8LB.TVi", "User" },
                    { 4, "noa", "$2b$11$x3B0T1lfU6yxlyIyzzg/XO82d.nm0GVUzjxs5GvO5ZztYj8LB.TVi", "User" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CreatedAt", "People", "Status", "TripId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Active", 1, 2 },
                    { 2, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Active", 1, 3 },
                    { 3, new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Active", 2, 2 },
                    { 4, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Active", 5, 3 },
                    { 5, new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Cancelled", 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "TagTrip",
                columns: new[] { "TagsId", "TripsId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 4 },
                    { 2, 3 },
                    { 2, 5 },
                    { 3, 1 },
                    { 3, 2 },
                    { 3, 4 },
                    { 4, 1 },
                    { 4, 3 },
                    { 4, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_TripId",
                table: "Bookings",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TagTrip_TripsId",
                table: "TagTrip",
                column: "TripsId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Name",
                table: "Users",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "TagTrip");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Trips");
        }
    }
}
