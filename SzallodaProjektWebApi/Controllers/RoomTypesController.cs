
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Models;
using SzallodaProjektWebApi.Data;
using SzallodaProjektWebApi.DTOs;

namespace SzallodaProjektWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly SzallodaDbContext _context;

        public RoomTypesController(SzallodaDbContext context)
        {
            _context = context;
        }

        // GET: api/RoomTypes
        // Szobatípusok listázása, rendezése és lapozása
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<RoomTypeResponseDTO>>> GetRoomTypes(
            int page = 1,
            int pageSize = 10,
            string sortBy = "name",
            bool descending = false)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Érvénytelen lapozási paraméter.");

            var query = _context.RoomTypes.AsNoTracking();

            // Rendezés
            query = sortBy.ToLower() switch
            {
                "name" => descending
                    ? query.OrderByDescending(r => r.Name)
                    : query.OrderBy(r => r.Name),

                "capacity" => descending
                    ? query.OrderByDescending(r => r.Capacity)
                    : query.OrderBy(r => r.Capacity),

                "price" => descending
                    ? query.OrderByDescending(r => r.PricePerNight)
                    : query.OrderBy(r => r.PricePerNight),

                _ => query.OrderBy(r => r.Name)
            };

            int totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RoomTypeResponseDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    PricePerNight = r.PricePerNight
                })
                .ToListAsync();

            return Ok(new PagedResultDTO<RoomTypeResponseDTO>
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Items = items
            });
        }

        // GET: api/RoomTypes/5
        // Egy szobatípus lekérdezése
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomTypeResponseDTO>> GetRoomType(int id)
        {
            var roomType = await _context.RoomTypes
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RoomTypeResponseDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    PricePerNight = r.PricePerNight
                })
                .FirstOrDefaultAsync();

            if (roomType == null)
                return NotFound("A keresett szobatípus nem található.");

            return Ok(roomType);
        }

        // POST: api/RoomTypes
        // Új szobatípus létrehozása
        [HttpPost]
        public async Task<ActionResult<RoomTypeResponseDTO>> CreateRoomType(
            RoomTypeCreateDTO dto)
        {
            var roomType = new RoomType
            {
                Name = dto.Name,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight
            };

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();

            var response = new RoomTypeResponseDTO
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight
            };

            return CreatedAtAction(
                nameof(GetRoomType),
                new { id = roomType.Id },
                response);
        }

        // PUT: api/RoomTypes/5
        // Szobatípus módosítása
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomType(
            int id,
            RoomTypeUpdateDTO dto)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound("A keresett szobatípus nem található.");

            roomType.Name = dto.Name;
            roomType.Capacity = dto.Capacity;
            roomType.PricePerNight = dto.PricePerNight;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/RoomTypes/5
        // Szobatípus törlése
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound("A keresett szobatípus nem található.");

            bool hasRooms = await _context.Rooms
                .AnyAsync(r => r.RoomTypeId == id);

            if (hasRooms)
                return Conflict("A szobatípus nem törölhető, mert szobák tartoznak hozzá.");

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
