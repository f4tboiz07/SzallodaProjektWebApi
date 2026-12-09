using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Data;
using SzallodaProjektWebApi.Models;
using SzallodaProjektWebApi.DTOs;

namespace SzallodaProjektWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestsController : ControllerBase
    {
        private readonly SzallodaDbContext _context;

        public GuestsController(SzallodaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<GuestResponseDTO>>> GetAll(
            int page = 1, int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _context.Guests.AsNoTracking();

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(g => g.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new GuestResponseDTO
                {
                    Id = g.Id,
                    Name = g.Name,
                    Email = g.Email,
                    Phone = g.Phone,
                    RegisteredAt = g.RegisteredAt
                })
                .ToListAsync();

            return Ok(new PagedResultDTO<GuestResponseDTO>
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Items = items
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GuestResponseDTO>> GetById(int id)
        {
            var guest = await _context.Guests
                .Where(g => g.Id == id)
                .Select(g => new GuestResponseDTO
                {
                    Id = g.Id,
                    Name = g.Name,
                    Email = g.Email,
                    Phone = g.Phone,
                    RegisteredAt = g.RegisteredAt
                })
                .FirstOrDefaultAsync();

            if (guest == null)
                return NotFound("A vendég nem található.");

            return Ok(guest);
        }

        [HttpPost]
        public async Task<ActionResult> Create(GuestCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                dto.Name.Length > 100 ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                    .IsValid(dto.Email))
                return BadRequest("Érvénytelen vendégadatok.");

            if (await _context.Guests.AnyAsync(g => g.Email == dto.Email))
                return Conflict("Ez az e-mail cím már regisztrálva van.");

            var guest = new Guest
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                RegisteredAt = DateTime.UtcNow
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = guest.Id }, guest.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, guestUpdateDTO dto)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound("A vendég nem található.");

            if (string.IsNullOrWhiteSpace(dto.Name) ||
                dto.Name.Length > 100 ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                    .IsValid(dto.Email))
                return BadRequest("Érvénytelen vendégadatok.");

            if (await _context.Guests.AnyAsync(g =>
                g.Email == dto.Email && g.Id != id))
                return Conflict("Ez az e-mail cím már használatban van.");

            guest.Name = dto.Name;
            guest.Email = dto.Email;
            guest.Phone = dto.Phone;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound("A vendég nem található.");

            if (await _context.Bookings.AnyAsync(b => b.GuestId == id))
                return Conflict("A vendéghez foglalások tartoznak, ezért nem törölhető.");

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}