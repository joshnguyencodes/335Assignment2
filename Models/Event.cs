using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }
        public required string Start { get; set; }
        public required string End { get; set; }
        public required string Summary { get; set; }
        public required string Description { get; set; }
        public required string Location { get; set; }
    }
}