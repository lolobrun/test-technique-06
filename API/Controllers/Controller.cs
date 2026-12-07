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

            bookings = bookings.OrderBy(x => x.Start).ToList();

            return bookings;
        }

        [HttpPost("/bookings")]
        public async Task<ActionResult<Booking>> CreateBookings(Booking booking)
        {
            if(booking.RoomId == ""  || booking.RoomId == null || booking.Title == "" || booking.Title == null || booking.Organizer == "" || booking.Organizer == null ||
                booking.Attendees == null || booking.Start == null || booking.End == null)
            {
                return StatusCode(400);
            }

            Room? room = await _context.Room.Where(x => x.Id == booking.RoomId).FirstOrDefaultAsync();

            if(room == null)
            {
                return StatusCode(404);
            }

            if(booking.Attendees < 1 || booking.Attendees > room.Capacity)
            {
                return StatusCode(400);
            }

            if(booking.Start > booking.End)
            {
                return StatusCode(400);
            }

            if(booking.Start.Hour < 8 || booking.Start.Hour > 18 || booking.End.Hour < 8 || booking.End.Hour > 18)
            {
                return StatusCode(400);
            }

            if(booking.Start.Date != booking.End.Date)
            {
                return StatusCode(400);
            }

            List<Booking> bookings = await _context.Booking.Where(x => x.RoomId == booking.RoomId).ToListAsync();

            bool anyConflictBooking = bookings.Any(x => (booking.Start > x.Start && booking.Start <= x.End) || (booking.End >= x.Start && booking.End < x.End));

            if (anyConflictBooking)
            {
                return StatusCode(409);
            }

            _context.Booking.Add(booking);
            await _context.SaveChangesAsync();

            return StatusCode(201, booking);
        }

        [HttpDelete("/bookings/{id}")]
        public async Task<ActionResult> DeleteBooking(int id)
        {
            Booking? booking = await _context.Booking.FindAsync(id);

            if(booking == null)
            {
                return StatusCode(404);
            }

            _context.Booking.Remove(booking);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
