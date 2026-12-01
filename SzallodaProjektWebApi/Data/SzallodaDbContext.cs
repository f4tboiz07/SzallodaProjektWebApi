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




    }
}
