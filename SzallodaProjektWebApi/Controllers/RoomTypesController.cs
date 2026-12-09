using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SzallodaProjektWebApi.Models;
using SzallodaProjektWebApi.Data;

[Route("api/[controller]")]
[ApiController]
public class RoomTypesController : ControllerBase
{
    private readonly SzallodaDbContext _context;
    public RoomTypesController(SzallodaDbContext context)
    {
        _context = context;
    }

    // GET: api/RoomType
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomType>>> GetRoomType()
    {
        return await _context.RoomTypes.ToListAsync();
    }

    // GET: api/RoomType/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomType>> GetRoomType(int id)
    {
        var roomtype = await _context.RoomTypes.FindAsync(id);

        if (roomtype == null)
        {
            return NotFound();
        }

        return roomtype;
    }

    // PUT: api/RoomType/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoomType(int? id, RoomType roomtype)
    {
        if (id != roomtype.Id)
        {
            return BadRequest();
        }

        _context.Entry(roomtype).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RoomTypeExists(id))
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

    // POST: api/RoomType
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<RoomType>> PostRoomType(RoomType roomtype)
    {
        _context.RoomTypes.Add(roomtype);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetRoomType", new { id = roomtype.Id }, roomtype);
    }

    // DELETE: api/RoomType/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomType(int? id)
    {
        var roomtype = await _context.RoomTypes.FindAsync(id);
        if (roomtype == null)
        {
            return NotFound();
        }

        _context.RoomTypes.Remove(roomtype);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool RoomTypeExists(int? id)
    {
        return _context.RoomTypes.Any(e => e.Id == id);
    }
}
