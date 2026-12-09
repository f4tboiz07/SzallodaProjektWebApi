using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Data;
using SzallodaProjektWebApi.DTOs;
using SzallodaProjektWebApi.Models;
using static SzallodaProjektWebApi.Models.Booking;

namespace SzallodaProjektWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly SzallodaDbContext _context;

        public ReviewsController(SzallodaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ReviewResponseDTO>>> GetAll(
            int page = 1, int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _context.Reviews.AsNoTracking();

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new ReviewResponseDTO
                {
                    Id = r.Id,
                    BookingId = r.BookingId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return Ok(new PagedResultDTO<ReviewResponseDTO>
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Items = items
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewResponseDTO>> GetById(int id)
        {
            var review = await _context.Reviews
                .Where(r => r.Id == id)
                .Select(r => new ReviewResponseDTO
                {
                    Id = r.Id,
                    BookingId = r.BookingId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (review == null)
                return NotFound("Az értékelés nem található.");

            return Ok(review);
        }

        [HttpPost]
        public async Task<ActionResult> Create(ReviewCreateDTO dto)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
                return BadRequest("Az értékelés 1 és 5 közötti lehet.");

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == dto.BookingId);

            if (booking == null)
                return NotFound("A foglalás nem található.");

            if (booking.Status != BookingStatus.Kijelentkezett)
                return BadRequest("Csak lezárult foglalás értékelhető.");

            if (await _context.Reviews.AnyAsync(r =>
                r.BookingId == dto.BookingId))
                return Conflict("Ehhez a foglaláshoz már tartozik értékelés.");

            var review = new Review
            {
                BookingId = dto.BookingId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = review.Id }, review.Id);
        }
    }
}