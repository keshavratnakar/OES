using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    public class User
    {

        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("username")]
        public string Username { get; set; } = null!;

        [Column("password_hash")]
        public string? PasswordHash { get; set; }
        
        [Column("email")]
        public string? Email { get; set; }

        [Column("role")]
        public string Role { get; set; } = "student";

        public ICollection<Attempt>? Attempts { get; set; } = new List<Attempt>();
    }
}
