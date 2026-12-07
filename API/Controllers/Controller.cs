using API.Data;
using API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    public class Controller : ControllerBase
    {
        private readonly APIContext _context;

        public Controller(APIContext context)
        {
            _context = context;
        }


        [HttpGet("/Rooms")]
        public async Task<ActionResult<List<Room>>> Rooms()
        {
            List<Room> rooms = await _context.Room.ToListAsync();

            return rooms;
        }

        [HttpGet("/Bookings")]
        public async Task<ActionResult<List<Booking>>> Bookings(string? roomId = null, string? date = null)
        {
            List<Booking> bookings = await _context.Booking.ToListAsync();

            if(roomId != null)
            {
                bookings = bookings.Where(x => x.RoomId == roomId).ToList();
            }

            if(date != null)
            {
                try
                {
                    DateTime convertedDate = DateTime.Parse(date);

                    bookings = bookings.Where(x => x.Start.Date == convertedDate.Date).ToList();
                }
                catch
                {
                    return BadRequest();
                }
            }

            return bookings;
        }
    }
}
