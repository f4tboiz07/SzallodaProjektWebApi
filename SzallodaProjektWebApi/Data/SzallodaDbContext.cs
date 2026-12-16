using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Models;
using static SzallodaProjektWebApi.Models.Booking;

namespace SzallodaProjektWebApi.Data
{
    public class SzallodaDbContext : DbContext
    {
        public SzallodaDbContext(DbContextOptions<SzallodaDbContext> options) : base(options)
        {

        }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoomType>(entity =>
            {
                entity.HasIndex(r => r.Name).IsUnique();

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_RoomType_Capacity",
                        "Capacity >= 1 AND Capacity <= 10"
                    );

                    t.HasCheckConstraint(
                        "CK_RoomType_PricePerNight",
                        "PricePerNight > 0"
                    );
                });
            }
            );

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasIndex(r => r.Number).IsUnique();

                entity.HasOne(r => r.RoomType)
                      .WithMany(rt => rt.Rooms)
                      .HasForeignKey(r => r.RoomTypeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.HasIndex(g => g.Email).IsUnique();
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Booking_CheckOut",
                        "CheckOut > CheckIn"
                    );

                    t.HasCheckConstraint(
                        "CK_Booking_NumberOfGuests",
                        "NumberOfGuests >= 1"
                    );

                    t.HasCheckConstraint(
                        "CK_Booking_TotalPrice",
                        "TotalPrice >= 0"
                    );
                });

                entity.HasOne(b => b.Guest)
                      .WithMany(g => g.Bookings)
                      .HasForeignKey(b => b.GuestId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(b => b.Room)
                      .WithMany(r => r.Bookings)
                      .HasForeignKey(b => b.RoomId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Review_Rating",
                        "Rating >= 1 AND Rating <= 5"
                    );
                });

                entity.HasOne(r => r.Booking)
                      .WithOne(b => b.Review)
                      .HasForeignKey<Review>(r => r.BookingId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed Data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Statikus referencia dátum: 2026. december 16.
            var referenceDate = new DateTime(2026, 12, 16, 8, 4, 20, DateTimeKind.Utc);

            // RoomTypes - 3 szobatípus
            var roomTypes = new[]
            {
                new RoomType { Id = 1, Name = "Egyágyas szoba", Capacity = 1, PricePerNight = 50m, Description = "Kompakt szoba egy személynek" },
                new RoomType { Id = 2, Name = "Kétágyas szoba", Capacity = 2, PricePerNight = 80m, Description = "Kényelmes szoba két személynek" },
                new RoomType { Id = 3, Name = "Apartman", Capacity = 4, PricePerNight = 150m, Description = "Tágas apartman család számára" }
            };
            modelBuilder.Entity<RoomType>().HasData(roomTypes);

            // Rooms - 8 szoba
            var rooms = new[]
            {
                new Room { Id = 1, Number = 101, Floor = 1, RoomTypeId = 1, IsActive = true },
                new Room { Id = 2, Number = 102, Floor = 1, RoomTypeId = 1, IsActive = true },
                new Room { Id = 3, Number = 201, Floor = 2, RoomTypeId = 2, IsActive = true },
                new Room { Id = 4, Number = 202, Floor = 2, RoomTypeId = 2, IsActive = true },
                new Room { Id = 5, Number = 203, Floor = 2, RoomTypeId = 2, IsActive = true },
                new Room { Id = 6, Number = 301, Floor = 3, RoomTypeId = 3, IsActive = true },
                new Room { Id = 7, Number = 302, Floor = 3, RoomTypeId = 3, IsActive = true },
                new Room { Id = 8, Number = 303, Floor = 3, RoomTypeId = 3, IsActive = false }
            };
            modelBuilder.Entity<Room>().HasData(rooms);

            // Guests - 5 vendég
            var guests = new[]
            {
                new Guest { Id = 1, Name = "Nagy János", Email = "nagy.janos@example.com", Phone = "+36201234567", RegisteredAt = referenceDate.AddDays(-365) },
                new Guest { Id = 2, Name = "Kovács Mária", Email = "kovacs.maria@example.com", Phone = "+36201234568", RegisteredAt = referenceDate.AddDays(-180) },
                new Guest { Id = 3, Name = "Szabó István", Email = "szabo.istvan@example.com", Phone = "+36201234569", RegisteredAt = referenceDate.AddDays(-90) },
                new Guest { Id = 4, Name = "Tóth Anna", Email = "toth.anna@example.com", Phone = "+36201234570", RegisteredAt = referenceDate.AddDays(-30) },
                new Guest { Id = 5, Name = "Kiss Péter", Email = "kiss.peter@example.com", Phone = "+36201234571", RegisteredAt = referenceDate.AddDays(-7) }
            };
            modelBuilder.Entity<Guest>().HasData(guests);

            // Bookings - 10 foglalás különböző állapotokkal
            var bookings = new[]
            {
                new Booking { Id = 1, GuestId = 1, RoomId = 1, CheckIn = referenceDate.AddDays(-10), CheckOut = referenceDate.AddDays(-8), NumberOfGuests = 1, Status = BookingStatus.Kijelentkezett, TotalPrice = 100m, CreatedAt = referenceDate.AddDays(-15) },
                new Booking { Id = 2, GuestId = 2, RoomId = 3, CheckIn = referenceDate.AddDays(-5), CheckOut = referenceDate.AddDays(-3), NumberOfGuests = 2, Status = BookingStatus.Kijelentkezett, TotalPrice = 160m, CreatedAt = referenceDate.AddDays(-10) },
                new Booking { Id = 3, GuestId = 3, RoomId = 4, CheckIn = referenceDate.AddDays(-2), CheckOut = referenceDate.AddDays(1), NumberOfGuests = 2, Status = BookingStatus.Bejelentkezett, TotalPrice = 240m, CreatedAt = referenceDate.AddDays(-5) },
                new Booking { Id = 4, GuestId = 4, RoomId = 2, CheckIn = referenceDate.AddDays(5), CheckOut = referenceDate.AddDays(7), NumberOfGuests = 1, Status = BookingStatus.Megerositett, TotalPrice = 100m, CreatedAt = referenceDate.AddDays(-2) },
                new Booking { Id = 5, GuestId = 5, RoomId = 5, CheckIn = referenceDate.AddDays(10), CheckOut = referenceDate.AddDays(12), NumberOfGuests = 2, Status = BookingStatus.Megerositett, TotalPrice = 160m, CreatedAt = referenceDate.AddDays(-1) },
                new Booking { Id = 6, GuestId = 1, RoomId = 6, CheckIn = referenceDate.AddDays(15), CheckOut = referenceDate.AddDays(18), NumberOfGuests = 4, Status = BookingStatus.Fuggo, TotalPrice = 450m, CreatedAt = referenceDate },
                new Booking { Id = 7, GuestId = 2, RoomId = 1, CheckIn = referenceDate.AddDays(20), CheckOut = referenceDate.AddDays(22), NumberOfGuests = 1, Status = BookingStatus.Fuggo, TotalPrice = 100m, CreatedAt = referenceDate },
                new Booking { Id = 8, GuestId = 3, RoomId = 7, CheckIn = referenceDate.AddDays(-20), CheckOut = referenceDate.AddDays(-18), NumberOfGuests = 4, Status = BookingStatus.Lemondott, TotalPrice = 300m, CreatedAt = referenceDate.AddDays(-25) },
                new Booking { Id = 9, GuestId = 4, RoomId = 3, CheckIn = referenceDate.AddDays(25), CheckOut = referenceDate.AddDays(27), NumberOfGuests = 2, Status = BookingStatus.Megerositett, TotalPrice = 160m, CreatedAt = referenceDate.AddDays(-3) },
                new Booking { Id = 10, GuestId = 5, RoomId = 4, CheckIn = referenceDate.AddDays(30), CheckOut = referenceDate.AddDays(33), NumberOfGuests = 2, Status = BookingStatus.Fuggo, TotalPrice = 240m, CreatedAt = referenceDate.AddDays(-1) }
            };
            modelBuilder.Entity<Booking>().HasData(bookings);

            // Reviews - Néhány értékelés a már lezárt foglalásokhoz
            var reviews = new[]
            {
                new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Kiváló szoba, tiszta és kényelmes. Ajánlom mindenkinek!", CreatedAt = referenceDate.AddDays(-8) },
                new Review { Id = 2, BookingId = 2, Rating = 4, Comment = "Nagyon szép helyen van az hotel. A személyzet kedves volt.", CreatedAt = referenceDate.AddDays(-2) },
                new Review { Id = 3, BookingId = 3, Rating = 5, Comment = "Kitűnő kiszolgálás, remek reggeli. Vissza fogunk jönni!", CreatedAt = referenceDate.AddDays(-1) }
            };
            modelBuilder.Entity<Review>().HasData(reviews);
        }


    }
}
