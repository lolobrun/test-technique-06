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
    }
}
