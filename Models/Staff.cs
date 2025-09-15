using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class Staff
    {
        [Key]
        public required string Name { get; set; }
        public required string Password { get; set; }
    }
}