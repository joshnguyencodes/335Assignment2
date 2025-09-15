using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class User
    {
        [Key]
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required string Address { get; set; }
    
    }
}