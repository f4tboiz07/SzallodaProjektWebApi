namespace SzallodaProjektWebApi.DTOs;
    public class RoomTypeOccupancyDto
    {
        public string RoomType { get; set; } = string.Empty;
        public int RoomCount { get; set; }
        public int BookedRooms { get; set; }
    }

    public class RevenueDto
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class RoomRatingDto
    {
        public int RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public double? AverageRating { get; set; }
    }

    public class TopGuestDto
    {
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int BookingCount { get; set; }
    }

