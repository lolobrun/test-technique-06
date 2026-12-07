using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using API.Models;
using Newtonsoft.Json;

namespace API.Data
{
    public class APIContext : DbContext
    {
        public APIContext (DbContextOptions<APIContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            string directory = Directory.GetCurrentDirectory();
            string path = Directory.GetParent(directory).FullName + "/rooms.json";

            List<Room> Rooms = new List<Room>();

            using (StreamReader r = new StreamReader(path))
            {
                string json = r.ReadToEnd();
                Rooms = JsonConvert.DeserializeObject<List<Room>>(json);
            }

            for(int i = 0; i < Rooms.Count;i++)
            {
                Rooms[i].RoomId = i + 1;
            }



            builder.Entity<Room>().HasData(Rooms);
        }

        public DbSet<API.Models.Room> Room { get; set; } = default!;
        public DbSet<API.Models.Booking> Booking { get; set; } = default!;
    }
}
