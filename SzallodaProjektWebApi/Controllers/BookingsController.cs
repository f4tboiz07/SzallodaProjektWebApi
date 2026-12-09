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
    public class BookingsController : ControllerBase
    {
        private readonly SzallodaDbContext _context;

        public BookingsController(SzallodaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<BookingResponseDTO>>> GetAll(
            DateTime? from,
            DateTime? to,
            BookingStatus? status,
            int? guestId,
            int page = 1,
            int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _context.Bookings
                .AsNoTracking()
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(b => b.CheckIn >= from.Value);

            if (to.HasValue)
                query = query.Where(b => b.CheckOut <= to.Value);

            if (status.HasValue)
                query = query.Where(b => b.Status == status.Value);

            if (guestId.HasValue)
                query = query.Where(b => b.GuestId == guestId.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookingResponseDTO
                {
                    Id = b.Id,
                    GuestId = b.GuestId,
                    GuestName = b.Guest!.Name,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room!.Number,
                    CheckIn = b.CheckIn,
                    CheckOut = b.CheckOut,
                    NumberOfGuests = b.NumberOfGuests,
                    Status = b.Status,
                    TotalPrice = b.TotalPrice,
                    CreatedAt = b.CreatedAt
                })
                .ToListAsync();

            return Ok(new PagedResultDTO<BookingResponseDTO>
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Items = items
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingResponseDTO>> GetById(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Where(b => b.Id == id)
                .Select(b => new BookingResponseDTO
                {
                    Id = b.Id,
                    GuestId = b.GuestId,
                    GuestName = b.Guest!.Name,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room!.Number,
                    CheckIn = b.CheckIn,
                    CheckOut = b.CheckOut,
                    NumberOfGuests = b.NumberOfGuests,
                    Status = b.Status,
                    TotalPrice = b.TotalPrice,
                    CreatedAt = b.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (booking == null)
                return NotFound("A foglalás nem található.");

            return Ok(booking);
        }

        [HttpPost]
        public async Task<ActionResult> Create(BookingCreateDTO dto)
        {
            if (dto.CheckOut <= dto.CheckIn)
                return BadRequest("A távozás napjának az érkezés után kell lennie.");

            if (dto.CheckIn.Date < DateTime.UtcNow.Date)
                return BadRequest("Múltbeli dátumra nem lehet foglalni.");

            if (dto.NumberOfGuests < 1)
                return BadRequest("Legalább egy vendég szükséges.");

            var guest = await _context.Guests.FindAsync(dto.GuestId);

            if (guest == null)
                return BadRequest("A megadott vendég nem létezik.");

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);

            if (room == null)
                return BadRequest("A megadott szoba nem létezik.");

            if (!room.IsActive)
                return BadRequest("A szoba jelenleg nem foglalható.");

            if (dto.NumberOfGuests > room.RoomType!.Capacity)
                return BadRequest("A vendégek száma meghaladja a szoba kapacitását.");

            var conflict = await _context.Bookings.AnyAsync(b =>
                b.RoomId == dto.RoomId &&
                b.Status != BookingStatus.Lemondott &&
                b.CheckIn < dto.CheckOut &&
                b.CheckOut > dto.CheckIn);

            if (conflict)
                return Conflict("A szoba erre az időszakra már foglalt.");

            int nights = (dto.CheckOut.Date - dto.CheckIn.Date).Days;

            decimal totalPrice = nights * room.RoomType.PricePerNight;

            var booking = new Booking
            {
                GuestId = dto.GuestId,
                RoomId = dto.RoomId,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                NumberOfGuests = dto.NumberOfGuests,
                Status = BookingStatus.Fuggo,
                TotalPrice = totalPrice,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = booking.Id }, booking.Id);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id, BookingStatusUpdateDTO dto)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound("A foglalás nem található.");

            bool validTransition =
                (booking.Status == BookingStatus.Fuggo &&
                    (dto.Status == BookingStatus.Megerositett ||
                     dto.Status == BookingStatus.Lemondott))
                ||
                (booking.Status == BookingStatus.Megerositett &&
                    (dto.Status == BookingStatus.Bejelentkezett ||
                     dto.Status == BookingStatus.Lemondott))
                ||
                (booking.Status == BookingStatus.Bejelentkezett &&
                    dto.Status == BookingStatus.Kijelentkezett);

            if (!validTransition)
                return BadRequest("Érvénytelen státuszváltás.");

            if (dto.Status == BookingStatus.Lemondott &&
                DateTime.Today >= booking.CheckIn.Date)
                return BadRequest("A foglalás csak az érkezés napja előtt mondható le.");

            booking.Status = dto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}