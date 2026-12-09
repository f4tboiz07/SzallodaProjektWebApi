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
        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public bool IsActive { get; set; } = true;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
