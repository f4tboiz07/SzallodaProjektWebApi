using System.ComponentModel.DataAnnotations;

namespace SzallodaProjektWebApi.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50,ErrorMessage ="A név max 50 karakter lehet.")]
        public string Name { get; set; }
        [Required]
        [Range(1,10,ErrorMessage ="A kapacitás 1 és 10 között kell legyen.")]
        public int Capacity { get; set; }
        [Required]
        [Range(0.01,double.MaxValue,ErrorMessage ="Az ár 0 és 1000 között kell legyen.")]
        public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
        public ICollection<Room> Rooms { get; set; } = new List<Room>();

    }
}
