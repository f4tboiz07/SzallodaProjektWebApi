using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SzallodaProjektWebApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Guests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: true),
                    RegisteredAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                    table.CheckConstraint("CK_RoomType_Capacity", "Capacity >= 1 AND Capacity <= 10");
                    table.CheckConstraint("CK_RoomType_PricePerNight", "PricePerNight > 0");
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Number = table.Column<int>(type: "INTEGER", nullable: false),
                    Floor = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GuestId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomId = table.Column<int>(type: "INTEGER", nullable: false),
                    CheckIn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CheckOut = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.CheckConstraint("CK_Booking_CheckOut", "CheckOut > CheckIn");
                    table.CheckConstraint("CK_Booking_NumberOfGuests", "NumberOfGuests >= 1");
                    table.CheckConstraint("CK_Booking_TotalPrice", "TotalPrice >= 0");
                    table.ForeignKey(
                        name: "FK_Bookings_Guests_GuestId",
                        column: x => x.GuestId,
                        principalTable: "Guests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookingId = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.CheckConstraint("CK_Review_Rating", "Rating >= 1 AND Rating <= 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "nagy.janos@example.com", "Nagy János", "+36201234567", new DateTime(2025, 12, 16, 8, 4, 20, 0, DateTimeKind.Utc) },
                    { 2, "kovacs.maria@example.com", "Kovács Mária", "+36201234568", new DateTime(2026, 6, 19, 8, 4, 20, 0, DateTimeKind.Utc) },
                    { 3, "szabo.istvan@example.com", "Szabó István", "+36201234569", new DateTime(2026, 9, 17, 8, 4, 20, 0, DateTimeKind.Utc) },
                    { 4, "toth.anna@example.com", "Tóth Anna", "+36201234570", new DateTime(2026, 11, 16, 8, 4, 20, 0, DateTimeKind.Utc) },
                    { 5, "kiss.peter@example.com", "Kiss Péter", "+36201234571", new DateTime(2026, 12, 9, 8, 4, 20, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 1, "Kompakt szoba egy személynek", "Egyágyas szoba", 50m },
                    { 2, 2, "Kényelmes szoba két személynek", "Kétágyas szoba", 80m },
                    { 3, 4, "Tágas apartman család számára", "Apartman", 150m }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "IsActive", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, 101, 1 },
                    { 2, 1, true, 102, 1 },
                    { 3, 2, true, 201, 2 },
                    { 4, 2, true, 202, 2 },
                    { 5, 2, true, 203, 2 },
                    { 6, 3, true, 301, 3 },
                    { 7, 3, true, 302, 3 },
                    { 8, 3, false, 303, 3 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 6, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 8, 4, 20, 0, DateTimeKind.Utc), 1, 1, 1, 3, 100m },
                    { 2, new DateTime(2026, 12, 11, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 6, 8, 4, 20, 0, DateTimeKind.Utc), 2, 2, 3, 3, 160m },
                    { 3, new DateTime(2026, 12, 14, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 17, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 11, 8, 4, 20, 0, DateTimeKind.Utc), 3, 2, 4, 2, 240m },
                    { 4, new DateTime(2026, 12, 21, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 23, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 14, 8, 4, 20, 0, DateTimeKind.Utc), 4, 1, 2, 1, 100m },
                    { 5, new DateTime(2026, 12, 26, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 15, 8, 4, 20, 0, DateTimeKind.Utc), 5, 2, 5, 1, 160m },
                    { 6, new DateTime(2026, 12, 31, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2027, 1, 3, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 16, 8, 4, 20, 0, DateTimeKind.Utc), 1, 4, 6, 0, 450m },
                    { 7, new DateTime(2027, 1, 5, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2027, 1, 7, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 16, 8, 4, 20, 0, DateTimeKind.Utc), 2, 1, 1, 0, 100m },
                    { 8, new DateTime(2026, 11, 26, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 11, 28, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 11, 21, 8, 4, 20, 0, DateTimeKind.Utc), 3, 4, 7, 4, 300m },
                    { 9, new DateTime(2027, 1, 10, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2027, 1, 12, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 8, 4, 20, 0, DateTimeKind.Utc), 4, 2, 3, 1, 160m },
                    { 10, new DateTime(2027, 1, 15, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2027, 1, 18, 8, 4, 20, 0, DateTimeKind.Utc), new DateTime(2026, 12, 15, 8, 4, 20, 0, DateTimeKind.Utc), 5, 2, 4, 0, 240m }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Kiváló szoba, tiszta és kényelmes. Ajánlom mindenkinek!", new DateTime(2026, 12, 8, 8, 4, 20, 0, DateTimeKind.Utc), 5 },
                    { 2, 2, "Nagyon szép helyen van az hotel. A személyzet kedves volt.", new DateTime(2026, 12, 14, 8, 4, 20, 0, DateTimeKind.Utc), 4 },
                    { 3, 3, "Kitűnő kiszolgálás, remek reggeli. Vissza fogunk jönni!", new DateTime(2026, 12, 15, 8, 4, 20, 0, DateTimeKind.Utc), 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_GuestId",
                table: "Bookings",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Guests_Email",
                table: "Guests",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_BookingId",
                table: "Reviews",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_Number",
                table: "Rooms",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypes_Name",
                table: "RoomTypes",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Guests");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
