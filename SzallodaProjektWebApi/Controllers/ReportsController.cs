using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Data;
using SzallodaProjektWebApi.DTOs;
using SzallodaProjektWebApi.Models;
using static SzallodaProjektWebApi.Models.Booking;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly SzallodaDbContext _context;
    public ReportsController(SzallodaDbContext context)
    {
        _context = context;
    }

    // GET: api/Room
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetRoom()
    {
        return await _context.Rooms.ToListAsync();
    }

    // GET: api/Room/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Room>> GetRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room == null)
        {
            return NotFound();
        }

        return room;
    }

    // PUT: api/Room/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoom(int? id, Room room)
    {
        if (id != room.Id)
        {
            return BadRequest();
        }

        _context.Entry(room).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RoomExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Room
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Room>> PostRoom(Room room)
    {
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetRoom", new { id = room.Id }, room);
    }

    // DELETE: api/Room/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int? id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool RoomExists(int? id)
    {
        return _context.Rooms.Any(e => e.Id == id);
    }


    [HttpGet("room-type-occupancy")]
    public async Task<ActionResult<IEnumerable<RoomTypeOccupancyDto>>> GetRoomTypeOccupancy(
       DateTime from, DateTime to)
    {
        if (to <= from)
            return BadRequest("A záró dátumnak későbbinek kell lennie a kezdő dátumnál.");

        var result = await _context.RoomTypes
            .AsNoTracking()
            .Select(rt => new RoomTypeOccupancyDto
            {
                RoomType = rt.Name,
                RoomCount = rt.Rooms.Count(),
                BookedRooms = rt.Rooms.Count(r =>
                    r.Bookings.Any(b =>
                        b.Status != BookingStatus.Lemondott &&
                        b.CheckIn < to &&
                        b.CheckOut > from))
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("revenue")]
    public async Task<ActionResult<RevenueDto>> GetRevenue(
        DateTime from, DateTime to)
    {
        if (to <= from)
            return BadRequest("A záró dátumnak későbbinek kell lennie a kezdő dátumnál.");

        var totalRevenue = await _context.Bookings
            .Where(b =>
                b.Status != BookingStatus.Lemondott &&
                b.CheckIn >= from &&
                b.CheckIn < to)
            .SumAsync(b => (decimal?)b.TotalPrice) ?? 0m;

        var result = new RevenueDto
        {
            From = from,
            To = to,
            TotalRevenue = totalRevenue
        };

        return Ok(result);
    }

    [HttpGet("room-ratings")]
    public async Task<ActionResult<IEnumerable<RoomRatingDto>>> GetRoomRatings()
    {
        var result = await _context.Rooms
            .AsNoTracking()
            .Select(r => new RoomRatingDto
            {
                RoomId = r.Id,
                RoomNumber = r.Number.ToString(),
                AverageRating = r.Bookings
                    .Where(b => b.Review != null)
                    .Select(b => (double?)b.Review!.Rating)
                    .Average()
            })
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("top-guests")]
    public async Task<ActionResult<IEnumerable<TopGuestDto>>> GetTopGuests(int count = 10)
    {
        if (count < 1 || count > 100)
            return BadRequest("A darabszám 1 és 100 között lehet.");

        var result = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.Status != BookingStatus.Lemondott)
            .GroupBy(b => new
            {
                b.GuestId,
                GuestName = b.Guest!.Name
            })
            .Select(g => new TopGuestDto
            {
                GuestId = g.Key.GuestId,
                GuestName = g.Key.GuestName,
                BookingCount = g.Count()
            })
            .OrderByDescending(g => g.BookingCount)
            .ThenBy(g => g.GuestName)
            .Take(count)
            .ToListAsync();

        return Ok(result);
    }
}

