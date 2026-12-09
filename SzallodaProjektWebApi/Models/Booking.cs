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
        public int NumberOfGuests { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        [Required]
        public BookingStatus Status { get; set; }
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
