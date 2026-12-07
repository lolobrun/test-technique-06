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

                    bookings = bookings.Where(x => x.Start.Date == convertedDate).ToList();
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
            if (string.IsNullOrWhiteSpace(booking.RoomId))
            {
                return BadRequest(new
                {
                    error = new { code = "VALIDATION_ERROR", message = "L'identifiant de la salle est obligatoire." }
                });
            }

            if (string.IsNullOrWhiteSpace(booking.Title))
            {
                return BadRequest(new
                {
                    error = new { code = "VALIDATION_ERROR", message = "Le titre de la réservation est obligatoire." }
                });
            }

            if (string.IsNullOrWhiteSpace(booking.Organizer))
            {
                return BadRequest(new
                {
                    error = new { code = "VALIDATION_ERROR", message = "Le nom de l'organisateur est obligatoire." }
                });
            }

            if (booking.Attendees == null || booking.Attendees < 1)
            {
                return BadRequest(new
                {
                    error = new { code = "VALIDATION_ERROR", message = "Le nombre de participants doit être au moins égal à 1." }
                });
            }

            if (booking.Start == null || booking.End == null)
            {
                return BadRequest(new
                {
                    error = new { code = "VALIDATION_ERROR", message = "Les dates et heures de début et de fin sont obligatoires." }
                });
            }

            Room? room = await _context.Room
                .FirstOrDefaultAsync(x => x.Id == booking.RoomId);

            if (room == null)
            {
                return NotFound(new
                {
                    error = new { code = "NOT_FOUND", message = "La salle demandée n'existe pas." }
                });
            }

            if (booking.Attendees > room.Capacity)
            {
                return BadRequest(new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = $"Le nombre de participants dépasse la capacité de la salle ({room.Capacity})."
                    }
                });
            }

            if (booking.Start >= booking.End)
            {
                return BadRequest(new
                {
                    error = new { code = "VALIDATION_ERROR", message = "La fin de la réservation doit être après son début." }
                });
            }

            if (booking.Start.Date != booking.End.Date)
            {
                return BadRequest(new
                {
                    error = new { code = "VALIDATION_ERROR", message = "La réservation doit se dérouler sur une seule journée." }
                });
            }

            if (booking.Start.TimeOfDay < TimeSpan.FromHours(8) ||
                booking.End.TimeOfDay > TimeSpan.FromHours(18))
            {
                return BadRequest(new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = "La réservation doit être comprise entre 08:00 et 18:00."
                    }
                });
            }

            bool hasConflict = await _context.Booking.AnyAsync(x =>
                x.RoomId == booking.RoomId &&
                booking.Start < x.End &&
                booking.End > x.Start);

            if (hasConflict)
            {
                return Conflict(new
                {
                    error = new { code = "CONFLICT", message = "Ce créneau est déjà réservé dans cette salle." }
                });
            }

            _context.Booking.Add(booking);
            await _context.SaveChangesAsync();

            return CreatedAtAction("Bookings",booking);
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
