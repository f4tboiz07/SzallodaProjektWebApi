using System.ComponentModel.DataAnnotations;

namespace SzallodaProjektWebApi.Models
{
    public class Room
    {
        public int Id { get; set; }
        [Required]
        public int Number { get; set; }
        [Required]
        public int Floor { get; set; }
        [Required]
        public int RoomTypeId { get; set; }
        [Required]
        public RoomType? RoomType { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
