
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Data;
using SzallodaProjektWebApi.DTOs;
using SzallodaProjektWebApi.Models;
using static SzallodaProjektWebApi.Models.Booking;

namespace SzallodaProjektWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly SzallodaDbContext _context;

        public RoomsController(SzallodaDbContext context)
        {
            _context = context;
        }

        // GET: api/Rooms
        // Szobák listázása, rendezése és lapozása
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<RoomResponseDto>>> GetRooms(
            int page = 1,
            int pageSize = 10,
            string sortBy = "number",
            bool descending = false)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Érvénytelen lapozási paraméter.");

            var query = _context.Rooms.AsNoTracking();

            query = sortBy.ToLower() switch
            {
                "number" => descending
                    ? query.OrderByDescending(r => r.Number)
                    : query.OrderBy(r => r.Number),

                "capacity" => descending
                    ? query.OrderByDescending(r => r.RoomType.Capacity)
                    : query.OrderBy(r => r.RoomType.Capacity),

                "price" => descending
                    ? query.OrderByDescending(r => r.RoomType.PricePerNight)
                    : query.OrderBy(r => r.RoomType.PricePerNight),

                _ => query.OrderBy(r => r.Number)
            };

            int totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RoomResponseDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    IsActive = r.IsActive,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight
                })
                .ToListAsync();

            return Ok(new PagedResultDTO<RoomResponseDto>
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Items = items
            });
        }

        // GET: api/Rooms/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomResponseDto>> GetRoom(int id)
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RoomResponseDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    IsActive = r.IsActive,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight
                })
                .FirstOrDefaultAsync();

            if (room == null)
                return NotFound("A keresett szoba nem található.");

            return Ok(room);
        }

        // POST: api/Rooms
        [HttpPost]
        public async Task<ActionResult<RoomResponseDto>> CreateRoom(
            RoomCreateDto dto)
        {
            var roomTypeExists = await _context.RoomTypes
                .AnyAsync(rt => rt.Id == dto.RoomTypeId);

            if (!roomTypeExists)
                return BadRequest("A megadott szobatípus nem létezik.");

            var room = new Room
            {
                Number = dto.Number,
                IsActive = dto.IsActive,
                RoomTypeId = dto.RoomTypeId
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetRoom),
                new { id = room.Id },
                new { room.Id, room.Number, room.IsActive, room.RoomTypeId });
        }

        // PUT: api/Rooms/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(
            int id,
            RoomUpdateDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound("A keresett szoba nem található.");

            var roomTypeExists = await _context.RoomTypes
                .AnyAsync(rt => rt.Id == dto.RoomTypeId);

            if (!roomTypeExists)
                return BadRequest("A megadott szobatípus nem létezik.");

            room.Number = dto.Number;
            room.IsActive = dto.IsActive;
            room.RoomTypeId = dto.RoomTypeId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Rooms/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound("A keresett szoba nem található.");

            bool hasBookings = await _context.Bookings
                .AnyAsync(b => b.RoomId == id);

            if (hasBookings)
                return Conflict("A szoba nem törölhető, mert foglalások tartoznak hozzá.");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Rooms/available
        // Szabad szobák keresése időszak és kapacitás alapján
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableRooms(
            DateTime checkIn,
            DateTime checkOut,
            int guests)
        {
            if (checkOut <= checkIn || guests < 1)
                return BadRequest("Érvénytelen időszak vagy vendégszám.");

            var rooms = await _context.Rooms
                .Where(r =>
                    r.IsActive &&
                    r.RoomType.Capacity >= guests &&
                    !r.Bookings.Any(b =>
                        b.Status != BookingStatus.Lemondott &&
                        b.CheckIn < checkOut &&
                        b.CheckOut > checkIn))
                .Select(r => new RoomResponseDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    IsActive = r.IsActive,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight
                })
                .ToListAsync();

            return Ok(rooms);
        }
    }
}
