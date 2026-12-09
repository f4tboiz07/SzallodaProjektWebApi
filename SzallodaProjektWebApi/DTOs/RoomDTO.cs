using System.ComponentModel.DataAnnotations;

namespace SzallodaProjektWebApi.DTOs
{
    public class  RoomCreateDto
    {
        [Range(1,9999)]
        public int Number { get; set; }

        public bool IsActive { get; set; } = true;

        [Range(1,int.MaxValue)]
        public int RoomTypeId { get; set; }
    }

    public class RoomUpdateDto
    {
        [Range(1, 9999)]
        public int Number { get; set; }
        public bool IsActive { get; set; } = true;
        [Range(1, int.MaxValue)]
        public int RoomTypeId { get; set; }
    }

    public class RoomResponseDto
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public bool IsActive { get; set; } = true;
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
    }
}
