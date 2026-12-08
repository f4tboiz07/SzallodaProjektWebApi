using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Models;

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
        }


    }
}
