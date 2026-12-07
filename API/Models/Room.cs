using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; } = 1;

        public string Id { get; set; } = null!;

        public string Name { get; set; } = null!;

        public int Capacity { get; set; }
    }
}
