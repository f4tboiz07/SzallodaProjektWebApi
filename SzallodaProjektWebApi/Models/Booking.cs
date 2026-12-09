using System.ComponentModel.DataAnnotations;

namespace SzallodaProjektWebApi.Models
{
    public class Booking
    {
        public int Id { get; set; }
        [Required]
        public int GuestId { get; set; }
        [Required]
        public int RoomId { get; set; }
        [Required]
        public DateTime CheckIn { get; set; }
        [Required]
        public DateTime CheckOut { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }
        [Required]
        public DateTime CreaetedAt { get; set; }

        public BookingStatus status { get; set; } = BookingStatus.Fuggo;
        public Guest? Guest { get; set; }
        public Room? Room { get; set; }
        public Review? Review { get; set; }

        public enum BookingStatus
        {
            Fuggo,
            Megerositett,
            Bejelentkezett,
            Kijelentkezett,
            Lemondott
        }

    }
}
