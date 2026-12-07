using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public Room Room { get; set; } = null!;

        public string RoomId { get; set; } = null!;

        public string Title { get; set; } = null!;

        public string Organizer { get; set; } = null!;

        public int Attendees { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }
    }
}
